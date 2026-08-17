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

    [Fact]
    public void DetectReturnsOkForCompleteRoundBiscuit()
    {
        using var image = CreateRoundBiscuitImage();
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
    }

    [Fact]
    public void DetectReturnsOkForCompleteBiscuitWithNormalDimples()
    {
        using var image = CreateRoundBiscuitImage();
        AddNormalBiscuitDimples(image);
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
    }

    [Fact]
    public void DetectReturnsOkForStandardBiscuitSampleImage()
    {
        var imagePath = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "..",
            "..",
            "..",
            "..",
            "IndustrialDefectDetection",
            "Samples",
            "ok",
            "ok_biscuit_standard_01.png"));
        using var image = Cv2.ImRead(imagePath, ImreadModes.Color);
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
    }

    [Fact]
    public void DetectReturnsNgForBiscuitWithMissingCorner()
    {
        using var image = CreateRoundBiscuitImage();
        Cv2.Rectangle(image, new Rect(62, 18, 30, 30), Scalar.White, -1);
        var detector = new DefectDetector();

        using var result = detector.Detect(image, DetectionParameters.Default);

        Assert.False(result.IsOk);
        Assert.Equal(1, result.DefectCount);
        Assert.Contains(result.Defects, defect => defect.Width >= 60 && defect.Height >= 60);
    }

    private static Mat CreateRoundBiscuitImage()
    {
        var image = new Mat(120, 120, MatType.CV_8UC3, Scalar.White);
        Cv2.Circle(image, new Point(60, 60), 42, new Scalar(70, 150, 220), -1);
        return image;
    }

    private static void AddNormalBiscuitDimples(Mat image)
    {
        foreach (var center in new[]
        {
            new Point(42, 42),
            new Point(60, 36),
            new Point(78, 43),
            new Point(48, 63),
            new Point(72, 68),
            new Point(58, 84)
        })
        {
            Cv2.Circle(image, center, 5, new Scalar(45, 110, 170), -1);
            Cv2.Circle(image, center, 4, new Scalar(20, 45, 65), -1);
        }
    }
}
