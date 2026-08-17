namespace IndustrialDefectDetection.Vision;

public sealed class DetectionParameters
{
    // 二值化阈值：低于该灰度值的深色区域会被当作前景候选。
    public int Threshold { get; init; } = 80;

    // 最小缺陷面积：用于过滤非常小的噪点轮廓。
    public double MinDefectArea { get; init; } = 30;

    public bool IsValid => MinDefectArea > 0;

    public static DetectionParameters Default => new();
}
