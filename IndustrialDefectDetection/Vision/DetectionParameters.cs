namespace IndustrialDefectDetection.Vision;

public sealed class DetectionParameters
{
    // 二值化阈值：低于该灰度值的深色区域会被当作前景候选。
    public int Threshold { get; init; } = 80;

    // 最小缺陷面积：用于过滤非常小的噪点轮廓。
    public double MinDefectArea { get; init; } = 120;

    // 饼干主体分割阈值：饼干通常比灰色检测台背景有更高的颜色饱和度。
    public int BiscuitBodySaturationThreshold { get; init; } = 35;

    // 主体面积与外接圆面积的比例过低时，认为饼干存在明显缺角。
    public double MissingCornerAreaRatioThreshold { get; init; } = 0.9;

    // 靠近饼干外边缘的暗区常是边缘阴影或烘烤边，默认不计入表面瑕疵。
    public double MinDistanceFromBiscuitEdge { get; init; } = 20;

    public bool IsValid => MinDefectArea > 0;

    public static DetectionParameters Default => new();
}
