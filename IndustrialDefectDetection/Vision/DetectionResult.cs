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

    // 检测层返回结构化结果，由 UI 决定如何显示，不直接依赖 WinForms 控件。
    public static DetectionResult From(Mat resultImage, IReadOnlyList<Rect> defects)
    {
        return new DetectionResult(resultImage, defects);
    }

    public void Dispose()
    {
        ResultImage.Dispose();
    }
}
