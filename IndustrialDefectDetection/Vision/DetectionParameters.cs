namespace IndustrialDefectDetection.Vision;

public sealed class DetectionParameters
{
    public int Threshold { get; init; } = 80;

    public double MinDefectArea { get; init; } = 30;

    public bool IsValid => MinDefectArea > 0;

    public static DetectionParameters Default => new();
}
