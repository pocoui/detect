using OpenCvSharp;

namespace IndustrialDefectDetection.Vision;

public sealed class DetectionResult : IDisposable
{
    private DetectionResult(Mat resultImage, IReadOnlyList<Rect> defects)
    {
        ResultImage = resultImage;
        Defects = defects;
    }

    public bool IsOk => DefectCount == 0;

    public int DefectCount => Defects.Count;

    public IReadOnlyList<Rect> Defects { get; }

    public Mat ResultImage { get; }

    public static DetectionResult From(Mat resultImage, IReadOnlyList<Rect> defects)
    {
        return new DetectionResult(resultImage, defects);
    }

    public void Dispose()
    {
        ResultImage.Dispose();
    }
}
