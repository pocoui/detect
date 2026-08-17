using IndustrialDefectDetection.Vision;
using OpenCvSharp;

namespace IndustrialDefectDetection.Tests;

public class DefectDetectorTests
{
    [Fact]
    public void DetectReturnsOkForCleanWhiteImage()
    {
        using var image = new Mat(100, 100, MatType.CV_8UC3, Scalar.White);
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
    }

    [Fact]
    public void DetectReturnsNgForLargeDarkSpot()
    {
        using var image = new Mat(100, 100, MatType.CV_8UC3, Scalar.White);
        Cv2.Rectangle(image, new Rect(40, 40, 20, 20), Scalar.Black, -1);
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.False(result.IsOk);
        Assert.Equal(1, result.DefectCount);
        Assert.Contains(result.Defects, defect => defect.Width >= 18 && defect.Height >= 18);
    }

    [Fact]
    public void DetectIgnoresDarkNoiseSmallerThanMinArea()
    {
        using var image = new Mat(100, 100, MatType.CV_8UC3, Scalar.White);
        Cv2.Rectangle(image, new Rect(50, 50, 2, 2), Scalar.Black, -1);
        var detector = new DefectDetector();
        var parameters = new DetectionParameters
        {
            Threshold = 80,
            MinDefectArea = 30
        };

        using var result = detector.Detect(image, parameters);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
    }
}
