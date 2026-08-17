using IndustrialDefectDetection.Vision;
using OpenCvSharp;

namespace IndustrialDefectDetection;

public partial class MainForm : Form
{
    private readonly DefectDetector detector = new();
    private string? currentImagePath;

    public MainForm()
    {
        InitializeComponent();
        ResetResult();
    }

    private void buttonSelectImage_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "选择产品图片",
            Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp|All Files|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        currentImagePath = dialog.FileName;
        ShowImage(Image.FromFile(currentImagePath));
        ResetResult();
    }

    private void buttonDetect_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(currentImagePath))
        {
            MessageBox.Show(this, "请先选择图片。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var parameters = new DetectionParameters
        {
            Threshold = (int)numericThreshold.Value,
            MinDefectArea = (double)numericMinArea.Value
        };

        if (!parameters.IsValid)
        {
            MessageBox.Show(this, "检测参数非法，请检查 Min Area。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            using var image = Cv2.ImRead(currentImagePath, ImreadModes.Color);
            if (image.Empty())
            {
                MessageBox.Show(this, "图片读取失败，请重新选择图片。", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var result = detector.Detect(image, parameters);
            ShowImage(ConvertMatToBitmap(result.ResultImage));
            labelResultValue.Text = result.IsOk ? "OK" : "NG";
            labelResultValue.ForeColor = result.IsOk ? Color.ForestGreen : Color.Firebrick;
            labelDefectCountValue.Text = result.DefectCount.ToString();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"检测失败：{ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ResetResult()
    {
        labelResultValue.Text = "-";
        labelResultValue.ForeColor = SystemColors.ControlText;
        labelDefectCountValue.Text = "0";
    }

    private void ShowImage(Image image)
    {
        var previous = pictureBoxProduct.Image;
        pictureBoxProduct.Image = image;
        previous?.Dispose();
    }

    private static Bitmap ConvertMatToBitmap(Mat image)
    {
        Cv2.ImEncode(".bmp", image, out var buffer);
        using var stream = new MemoryStream(buffer);
        using var bitmap = new Bitmap(stream);
        return new Bitmap(bitmap);
    }
}
