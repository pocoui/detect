using IndustrialDefectDetection.Vision;

namespace IndustrialDefectDetection.Tests;

public class DetectionParametersTests
{
    [Fact]
    public void DefaultParametersUseDemoFriendlyValues()
    {
        var parameters = DetectionParameters.Default;

        Assert.Equal(80, parameters.Threshold);
        Assert.Equal(120, parameters.MinDefectArea);
    }

    [Fact]
    public void IsValidRejectsNonPositiveMinDefectArea()
    {
        var parameters = new DetectionParameters
        {
            Threshold = 80,
            MinDefectArea = 0
        };

        Assert.False(parameters.IsValid);
    }
}
