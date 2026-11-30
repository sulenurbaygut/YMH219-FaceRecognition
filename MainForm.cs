using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using OpenCvSharp.Extensions;
namespace YMH219;

public class MainForm : Form
{
    readonly PictureBox picture = new() { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(30,35,45) };
    readonly Label state = new() { Dock = DockStyle.Fill, Padding = new Padding(8), Text = "Model yükleniyor...", AutoEllipsis = true };
    readonly ComboBox label = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 115 };
    readonly List<Button> actions = new();
    readonly Button stop;
    FaceProcessor? processor;
    Mat? current;
    CancellationTokenSource? cameraCancel;
    Task? cameraTask;
    bool busy, closing;

    public MainForm()
    {
        Text = "OpenCV Yerel Yüz Algılama | YMH 219";
        ClientSize = new System.Drawing.Size(1040, 680);
        MinimumSize = new System.Drawing.Size(850, 480);
        BackColor = Color.FromArgb(239,244,249);
        Font = new Font("Segoe UI", 10);
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 4, Padding = new Padding(10) };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 85));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        var title = new Label { Text = "OpenCV | Yerel Yüz Algılama", Font = new Font("Segoe UI", 19, FontStyle.Bold), Dock = DockStyle.Fill, ForeColor = Color.FromArgb(22,42,65) };
        var top = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = true, Padding = new Padding(2) };
        actions.Add(B(top, "Kamera Başlat", StartCamera));
        stop = B(top, "Kamera Durdur", StopCamera);
        actions.Add(B(top, "Görüntü Seç", Choose));
        label.Items.AddRange(new object[] { "Örnek A", "Örnek B" }); label.SelectedIndex = 0;
        top.Controls.Add(label);
        actions.Add(B(top, "Yerel Örnek Ekle", AddSample));
        actions.Add(B(top, "Örnekleri Temizle", ClearSamples));
        top.Controls.Add(new Label { Text = "Yalnızca izinli veya sentetik yerel örnekler. Örnekler RAM'de kalır.", AutoSize = true, Margin = new Padding(6,8,0,0) });
        layout.Controls.Add(title, 0, 0); layout.Controls.Add(top, 0, 1);
        layout.Controls.Add(picture, 0, 2); layout.Controls.Add(state, 0, 3);
        Controls.Add(layout);
        Shown += async (_, _) => await InitializeModel();
        FormClosing += OnClosing;
        RefreshButtons();
    }
    static Button B(FlowLayoutPanel p, string title, Func<Task> action)
    {
        var b = new Button { Text = title, AutoSize = true, Height = 32 };
        b.Click += async (_, _) => await action(); p.Controls.Add(b); return b;
    }
    void RefreshButtons()
    {
        foreach (var b in actions) b.Enabled = processor != null && !busy && cameraCancel == null && !closing;
        label.Enabled = processor != null && !busy && cameraCancel == null && !closing;
        stop.Enabled = cameraCancel != null && !cameraCancel.IsCancellationRequested && !closing;
    }
    async Task InitializeModel()
    {
        busy = true; RefreshButtons();
        try { processor = await Task.Run(() => new FaceProcessor(Path.Combine(AppContext.BaseDirectory, "haarcascade_frontalface_default.xml"))); state.Text = "Model hazır. Kamera başlatın veya görüntü seçin."; }
        catch (Exception e) { Error("Model yüklenemedi", e); }
        finally { busy = false; RefreshButtons(); }
    }
    void Error(string title, Exception e) { state.Text = title + ": " + e.Message; if (!closing) MessageBox.Show(this, state.Text, "Uyarı"); }
    static Mat SmallFrame(Mat source)
    {
        double factor = Math.Min(1.0, 800.0 / Math.Max(source.Width, source.Height));
        if (factor >= 1) return source.Clone();
        var resized = new Mat();
        try { Cv2.Resize(source, resized, new OpenCvSharp.Size(Math.Max(1,(int)(source.Width*factor)), Math.Max(1,(int)(source.Height*factor))), 0, 0, InterpolationFlags.Area); return resized; }
        catch { resized.Dispose(); throw; }
    }
    (Bitmap Image, string Info) RenderFrame(Mat frame)
    {
        using var display = frame.Clone();
        var faces = processor!.Detect(frame);
        var descriptions = new List<string>();
        foreach (var face in faces)
        {
            var result = processor.Match(frame, face);
            Cv2.Rectangle(display, face, new Scalar(50,205,50), 2);
            string tag = result.Label.Replace("Örnek", "Ornek").Replace("Bilinmiyor", "Unknown").Replace("kümesi", "kumesi");
            Cv2.PutText(display, tag, new OpenCvSharp.Point(face.X, Math.Max(18,face.Y-7)), HersheyFonts.HersheySimplex, 0.6, new Scalar(50,205,50), 2);
            descriptions.Add(result.Similarity > 0 ? $"{result.Label} ({result.Similarity:P0} görsel benzerlik)" : result.Label);
        }
        return (BitmapConverter.ToBitmap(display), $"Yüz: {faces.Length} | Örnek: {processor.SampleCount} | Sınıf: {processor.LabelCount}\n{string.Join(" / ", descriptions)}");
    }
    void Display((Bitmap Image, string Info) rendered, string mode)
    {
        var old = picture.Image; picture.Image = rendered.Image; old?.Dispose(); state.Text = mode + " | " + rendered.Info;
    }
    void ReplaceCurrent(Mat frame) { current?.Dispose(); current = frame; }
    Task StartCamera()
    {
        if (processor == null || busy || cameraCancel != null) return Task.CompletedTask;
        cameraCancel = new CancellationTokenSource(); RefreshButtons();
        state.Text = "Kamera açılıyor...";
        cameraTask = CameraLoop(cameraCancel.Token);
        return Task.CompletedTask;
    }
    async Task CameraLoop(CancellationToken token)
    {
        VideoCapture? capture = null;
        try
        {
            capture = await Task.Run(() => {
                var c = new VideoCapture(0);
                if (!c.IsOpened()) { c.Dispose(); throw new InvalidOperationException("Kamera açılamadı. Kamera izinlerini kontrol edin."); }
                return c;
            });
            while (!token.IsCancellationRequested)
            {
                var result = await Task.Run(() => {
                    using var raw = new Mat();
                    if (!capture.Read(raw) || raw.Empty()) throw new InvalidOperationException("Kameradan görüntü alınamadı.");
                    var frame = SmallFrame(raw);
                    try { return (Frame: frame, Rendered: RenderFrame(frame)); }
                    catch { frame.Dispose(); throw; }
                });
                if (token.IsCancellationRequested) { result.Frame.Dispose(); result.Rendered.Image.Dispose(); break; }
                ReplaceCurrent(result.Frame); Display(result.Rendered, "Kamera aktif");
                await Task.Delay(180, token);
            }
        }
        catch (OperationCanceledException) { }
        catch (Exception e) { if (!token.IsCancellationRequested) Error("Kamera hatası", e); }
        finally
        {
            if (capture != null) await Task.Run(() => capture.Dispose());
            bool cancelled = token.IsCancellationRequested;
            cameraCancel?.Dispose(); cameraCancel = null;
            if (cancelled && !closing) state.Text = "Kamera durdu. Son görüntü korunuyor.";
            RefreshButtons();
        }
    }
    async Task StopCamera()
    {
        if (cameraCancel == null) return;
        cameraCancel.Cancel(); state.Text = "Kamera durduruluyor..."; RefreshButtons();
        if (cameraTask != null) await cameraTask;
    }
    async Task Choose()
    {
        if (busy || processor == null || cameraCancel != null) return;
        using var d = new OpenFileDialog { Filter = "Görüntü|*.png;*.jpg;*.jpeg;*.bmp" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        string path = d.FileName; busy = true; RefreshButtons(); state.Text = "Görüntü işleniyor...";
        try
        {
            var result = await Task.Run(() => {
                using var raw = Cv2.ImDecode(File.ReadAllBytes(path), ImreadModes.Color);
                if (raw.Empty()) throw new InvalidOperationException("Görüntü okunamadı.");
                var frame = SmallFrame(raw);
                try { return (Frame: frame, Rendered: RenderFrame(frame)); }
                catch { frame.Dispose(); throw; }
            });
            ReplaceCurrent(result.Frame); Display(result.Rendered, "Yerel görüntü");
        }
        catch (Exception e) { Error("Görüntü açılamadı", e); }
        finally { busy = false; RefreshButtons(); }
    }
    async Task AddSample()
    {
        if (busy || processor == null || cameraCancel != null) return;
        if (current == null) { MessageBox.Show(this, "Önce bir görüntü seçin veya kamerayı başlatıp durdurun."); return; }
        if (MessageBox.Show(this, "Görüntü size mi ait, açık izinli mi veya sentetik mi? Örnek RAM'de tutulur.", "Yerel örnek onayı", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        string tag = label.Text; busy = true; RefreshButtons(); state.Text = "Örnek işleniyor...";
        try { var rendered = await Task.Run(() => { processor.AddSample(current, tag); return RenderFrame(current); }); Display(rendered, "Yerel örnek eklendi"); }
        catch (Exception e) { Error("Örnek eklenemedi", e); }
        finally { busy = false; RefreshButtons(); }
    }
    async Task ClearSamples()
    {
        if (busy || processor == null || cameraCancel != null) return;
        busy = true; RefreshButtons();
        try { processor.Clear(); if (current != null) Display(await Task.Run(() => RenderFrame(current)), "Örnekler temizlendi"); else state.Text = "Örnekler temizlendi."; }
        catch (Exception e) { Error("Örnek temizleme hatası", e); }
        finally { busy = false; RefreshButtons(); }
    }
    async void OnClosing(object? sender, FormClosingEventArgs e)
    {
        if (closing) return;
        if (busy) { e.Cancel = true; state.Text = "İşlem tamamlandıktan sonra pencereyi kapatabilirsiniz."; return; }
        if (cameraCancel != null)
        {
            e.Cancel = true; await StopCamera(); Close(); return;
        }
        closing = true; current?.Dispose(); processor?.Dispose(); picture.Image?.Dispose();
    }
}
