using OpenCvSharp;
namespace YMH219;
// Yalnızca yerel, izinli örneklerin görsel benzerliğini gösterir; kimlik doğrulama sistemi değildir.
public sealed class FaceProcessor:IDisposable {
 readonly CascadeClassifier detector;readonly List<(string Label,Mat Sample)> samples=new();
 public int SampleCount=>samples.Count;public int LabelCount=>samples.Select(x=>x.Label).Distinct().Count();
 public FaceProcessor(string model){if(!File.Exists(model))throw new FileNotFoundException("Yüz algılama model dosyası bulunamadı.",model);detector=new CascadeClassifier(model);if(detector.Empty()){detector.Dispose();throw new InvalidOperationException("Model açılamadı.");}}
 public Rect[] Detect(Mat image){using var gray=new Mat();Cv2.CvtColor(image,gray,ColorConversionCodes.BGR2GRAY);Cv2.EqualizeHist(gray,gray);return detector.DetectMultiScale(gray,1.1,5, minSize:new OpenCvSharp.Size(55,55));}
 static Mat Feature(Mat image,Rect rect){using var crop=new Mat(image,rect);using var gray=new Mat();Cv2.CvtColor(crop,gray,ColorConversionCodes.BGR2GRAY);var result=new Mat();Cv2.Resize(gray,result,new OpenCvSharp.Size(64,64));Cv2.EqualizeHist(result,result);return result;}
 public void AddSample(Mat image,string label){var faces=Detect(image);if(faces.Length!=1)throw new InvalidOperationException("Örnek görüntüde tam olarak bir yüz bulunmalıdır.");samples.Add((label,Feature(image,faces[0])));}
 public (string Label,double Similarity) Match(Mat image,Rect rect){if(LabelCount<2)return ("Örnek kümesi gerekli",0);using var feature=Feature(image,rect);double best=double.PositiveInfinity;string label="Bilinmiyor";foreach(var s in samples){double distance=Cv2.Norm(feature,s.Sample,NormTypes.L2)/64.0; if(distance<best){best=distance;label=s.Label;}}double similarity=Math.Clamp(1-best/255.0,0,1);return (best>85?"Bilinmiyor":label,similarity);}
 public void Clear(){foreach(var s in samples)s.Sample.Dispose();samples.Clear();}
 public void Dispose(){Clear();detector.Dispose();}
}
