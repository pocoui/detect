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

        var resultImage = image.Clone();
        using var gray = new Mat();
        using var blurred = new Mat();
        using var binary = new Mat();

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
            if (area < parameters.MinDefectArea)
            {
                continue;
            }

            var rect = Cv2.BoundingRect(contour);
            defects.Add(rect);
            Cv2.Rectangle(resultImage, rect, Scalar.Red, 2);
        }

        return DetectionResult.From(resultImage, defects);
    }
}
