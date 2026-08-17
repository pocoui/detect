using OpenCvSharp;

namespace IndustrialDefectDetection.Vision;

public sealed class DefectDetector
{
    public DetectionResult Detect(Mat image, DetectionParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(image);
        ArgumentNullException.ThrowIfNull(parameters);

        if (image.Empty())
        {
            throw new ArgumentException("Image is empty.", nameof(image));
        }

        if (!parameters.IsValid)
        {
            throw new ArgumentException("Detection parameters are invalid.", nameof(parameters));
        }

        // 克隆原图作为可视化结果图，避免直接修改输入图像。
        var resultImage = image.Clone();
        using var gray = new Mat();
        using var blurred = new Mat();
        using var binary = new Mat();

        // 基础视觉流水线：灰度化 -> 降噪 -> 反向二值化 -> 轮廓检测。
        // BinaryInv 会把低于阈值的深色缺陷转成白色前景，便于 FindContours 提取。
        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(5, 5), 0);
        Cv2.Threshold(blurred, binary, parameters.Threshold, 255, ThresholdTypes.BinaryInv);
        Cv2.FindContours(
            binary,
            out OpenCvSharp.Point[][] contours,
            out _,
            RetrievalModes.External,
            ContourApproximationModes.ApproxSimple);

        var defects = new List<Rect>();

        foreach (var contour in contours)
        {
            var area = Cv2.ContourArea(contour);
            // 小面积轮廓通常是噪点，使用 MinDefectArea 做最简单的缺陷过滤。
            if (area < parameters.MinDefectArea)
            {
                continue;
            }

            var rect = Cv2.BoundingRect(contour);
            defects.Add(rect);
            // 在结果图上画框，让用户能直观看到算法检测到的位置。
            Cv2.Rectangle(resultImage, rect, Scalar.Red, 2);
        }

        return DetectionResult.From(resultImage, defects);
    }
}
