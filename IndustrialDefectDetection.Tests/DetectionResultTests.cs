using IndustrialDefectDetection.Vision;
using OpenCvSharp;

namespace IndustrialDefectDetection.Tests;

public class DetectionResultTests
{
    [Fact]
    public void FromDefectsReturnsOkWhenNoDefectsExist()
    {
        using var image = new Mat(20, 20, MatType.CV_8UC3, Scalar.White);

        var result = DetectionResult.From(image, []);

        Assert.True(result.IsOk);
        Assert.Equal(0, result.DefectCount);
        Assert.Empty(result.Defects);
        Assert.Same(image, result.ResultImage);
    }

    [Fact]
    public void FromDefectsReturnsNgWhenDefectsExist()
    {
        using var image = new Mat(20, 20, MatType.CV_8UC3, Scalar.White);
        var defects = new[] { new Rect(2, 3, 4, 5) };

        var result = DetectionResult.From(image, defects);

        Assert.False(result.IsOk);
        Assert.Equal(1, result.DefectCount);
        Assert.Equal(defects, result.Defects);
    }
}
