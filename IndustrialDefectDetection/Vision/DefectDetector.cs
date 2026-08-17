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
        using var bodyMask = CreateBiscuitBodyMask(image, parameters, out var hasBiscuitBody);
        using var defectMask = new Mat();
        using var distanceFromEdge = new Mat();

        // 基础视觉流水线：灰度化 -> 降噪 -> 反向二值化 -> 轮廓检测。
        // BinaryInv 会把低于阈值的深色缺陷转成白色前景，便于 FindContours 提取。
        Cv2.CvtColor(image, gray, ColorConversionCodes.BGR2GRAY);
        Cv2.GaussianBlur(gray, blurred, new OpenCvSharp.Size(5, 5), 0);
        Cv2.Threshold(blurred, binary, parameters.Threshold, 255, ThresholdTypes.BinaryInv);
        Cv2.BitwiseAnd(binary, bodyMask, defectMask);
        Cv2.DistanceTransform(bodyMask, distanceFromEdge, DistanceTypes.L2, DistanceTransformMasks.Mask3);
        Cv2.FindContours(
            defectMask,
            out OpenCvSharp.Point[][] contours,
            out _,
            RetrievalModes.External,
            ContourApproximationModes.ApproxSimple);

        var defects = new List<Rect>();
        DetectDarkDefects(contours, parameters, distanceFromEdge, resultImage, defects);
        if (hasBiscuitBody)
        {
            DetectMissingCorner(bodyMask, parameters, resultImage, defects);
        }

        return DetectionResult.From(resultImage, defects);
    }

    private static Mat CreateBiscuitBodyMask(
        Mat image,
        DetectionParameters parameters,
        out bool hasBiscuitBody)
    {
        var hsv = new Mat();
        var bodyMask = new Mat();
        var channels = Array.Empty<Mat>();

        try
        {
            Cv2.CvtColor(image, hsv, ColorConversionCodes.BGR2HSV);
            channels = Cv2.Split(hsv);
            Cv2.Threshold(
                channels[1],
                bodyMask,
                parameters.BiscuitBodySaturationThreshold,
                255,
                ThresholdTypes.Binary);
            Cv2.MorphologyEx(
                bodyMask,
                bodyMask,
                MorphTypes.Close,
                Cv2.GetStructuringElement(MorphShapes.Ellipse, new OpenCvSharp.Size(9, 9)));

            hasBiscuitBody = Cv2.CountNonZero(bodyMask) >= 1500;
            if (!hasBiscuitBody)
            {
                bodyMask.SetTo(Scalar.White);
            }

            return bodyMask;
        }
        finally
        {
            foreach (var channel in channels)
            {
                channel.Dispose();
            }

            hsv.Dispose();
        }
    }

    private static void DetectDarkDefects(
        OpenCvSharp.Point[][] contours,
        DetectionParameters parameters,
        Mat distanceFromEdge,
        Mat resultImage,
        List<Rect> defects)
    {
        foreach (var contour in contours)
        {
            var area = Cv2.ContourArea(contour);
            // 小面积轮廓通常是噪点，使用 MinDefectArea 做最简单的缺陷过滤。
            if (area < parameters.MinDefectArea)
            {
                continue;
            }

            var rect = Cv2.BoundingRect(contour);
            var centerX = Math.Clamp(rect.X + rect.Width / 2, 0, distanceFromEdge.Cols - 1);
            var centerY = Math.Clamp(rect.Y + rect.Height / 2, 0, distanceFromEdge.Rows - 1);
            var edgeDistance = distanceFromEdge.At<float>(centerY, centerX);
            if (edgeDistance < parameters.MinDistanceFromBiscuitEdge)
            {
                continue;
            }

            defects.Add(rect);
            // 在结果图上画框，让用户能直观看到算法检测到的位置。
            Cv2.Rectangle(resultImage, rect, Scalar.Red, 2);
        }
    }

    private static void DetectMissingCorner(
        Mat bodyMask,
        DetectionParameters parameters,
        Mat resultImage,
        List<Rect> defects)
    {
        Cv2.FindContours(
            bodyMask,
            out OpenCvSharp.Point[][] bodyContours,
            out _,
            RetrievalModes.External,
            ContourApproximationModes.ApproxSimple);

        var bodyContour = bodyContours
            .Select(contour => new { Contour = contour, Area = Cv2.ContourArea(contour) })
            .Where(item => item.Area >= 1500)
            .OrderByDescending(item => item.Area)
            .FirstOrDefault();

        if (bodyContour is null)
        {
            return;
        }

        Cv2.MinEnclosingCircle(bodyContour.Contour, out _, out var radius);
        var enclosingCircleArea = Math.PI * radius * radius;
        if (enclosingCircleArea <= 0)
        {
            return;
        }

        var areaRatio = bodyContour.Area / enclosingCircleArea;
        if (areaRatio >= parameters.MissingCornerAreaRatioThreshold)
        {
            return;
        }

        var rect = Cv2.BoundingRect(bodyContour.Contour);
        defects.Add(rect);
        Cv2.Rectangle(resultImage, rect, Scalar.Red, 2);
    }
}
