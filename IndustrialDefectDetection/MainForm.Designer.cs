namespace IndustrialDefectDetection;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;
    private PictureBox pictureBoxProduct;
    private Button buttonSelectImage;
    private Button buttonDetect;
    private Label labelThreshold;
    private NumericUpDown numericThreshold;
    private Label labelMinArea;
    private NumericUpDown numericMinArea;
    private Label labelResult;
    private Label labelResultValue;
    private Label labelDefectCount;
    private Label labelDefectCountValue;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            pictureBoxProduct.Image?.Dispose();
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        pictureBoxProduct = new PictureBox();
        buttonSelectImage = new Button();
        buttonDetect = new Button();
        labelThreshold = new Label();
        numericThreshold = new NumericUpDown();
        labelMinArea = new Label();
        numericMinArea = new NumericUpDown();
        labelResult = new Label();
        labelResultValue = new Label();
        labelDefectCount = new Label();
        labelDefectCountValue = new Label();
        ((System.ComponentModel.ISupportInitialize)pictureBoxProduct).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericThreshold).BeginInit();
        ((System.ComponentModel.ISupportInitialize)numericMinArea).BeginInit();
        SuspendLayout();
        // 
        // pictureBoxProduct
        // 
        pictureBoxProduct.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pictureBoxProduct.BackColor = Color.WhiteSmoke;
        pictureBoxProduct.BorderStyle = BorderStyle.FixedSingle;
        pictureBoxProduct.Location = new Point(18, 18);
        pictureBoxProduct.Name = "pictureBoxProduct";
        pictureBoxProduct.Size = new Size(764, 420);
        pictureBoxProduct.SizeMode = PictureBoxSizeMode.Zoom;
        pictureBoxProduct.TabIndex = 0;
        pictureBoxProduct.TabStop = false;
        // 
        // buttonSelectImage
        // 
        buttonSelectImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonSelectImage.Location = new Point(18, 458);
        buttonSelectImage.Name = "buttonSelectImage";
        buttonSelectImage.Size = new Size(120, 34);
        buttonSelectImage.TabIndex = 1;
        buttonSelectImage.Text = "选择图片";
        buttonSelectImage.UseVisualStyleBackColor = true;
        buttonSelectImage.Click += buttonSelectImage_Click;
        // 
        // buttonDetect
        // 
        buttonDetect.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        buttonDetect.Location = new Point(154, 458);
        buttonDetect.Name = "buttonDetect";
        buttonDetect.Size = new Size(120, 34);
        buttonDetect.TabIndex = 2;
        buttonDetect.Text = "开始检测";
        buttonDetect.UseVisualStyleBackColor = true;
        buttonDetect.Click += buttonDetect_Click;
        // 
        // labelThreshold
        // 
        labelThreshold.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelThreshold.AutoSize = true;
        labelThreshold.Location = new Point(304, 466);
        labelThreshold.Name = "labelThreshold";
        labelThreshold.Size = new Size(77, 20);
        labelThreshold.TabIndex = 3;
        labelThreshold.Text = "Threshold:";
        // 
        // numericThreshold
        // 
        numericThreshold.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        numericThreshold.Location = new Point(387, 462);
        numericThreshold.Maximum = 255;
        numericThreshold.Name = "numericThreshold";
        numericThreshold.Size = new Size(80, 27);
        numericThreshold.TabIndex = 4;
        numericThreshold.Value = 80;
        // 
        // labelMinArea
        // 
        labelMinArea.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelMinArea.AutoSize = true;
        labelMinArea.Location = new Point(492, 466);
        labelMinArea.Name = "labelMinArea";
        labelMinArea.Size = new Size(72, 20);
        labelMinArea.TabIndex = 5;
        labelMinArea.Text = "Min Area:";
        // 
        // numericMinArea
        // 
        numericMinArea.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        numericMinArea.DecimalPlaces = 1;
        numericMinArea.Increment = 5;
        numericMinArea.Location = new Point(570, 462);
        numericMinArea.Maximum = 100000;
        numericMinArea.Minimum = 1;
        numericMinArea.Name = "numericMinArea";
        numericMinArea.Size = new Size(90, 27);
        numericMinArea.TabIndex = 6;
        numericMinArea.Value = 120;
        // 
        // labelResult
        // 
        labelResult.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelResult.AutoSize = true;
        labelResult.Location = new Point(18, 516);
        labelResult.Name = "labelResult";
        labelResult.Size = new Size(55, 20);
        labelResult.TabIndex = 7;
        labelResult.Text = "Result:";
        // 
        // labelResultValue
        // 
        labelResultValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelResultValue.AutoSize = true;
        labelResultValue.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        labelResultValue.Location = new Point(121, 511);
        labelResultValue.Name = "labelResultValue";
        labelResultValue.Size = new Size(22, 27);
        labelResultValue.TabIndex = 8;
        labelResultValue.Text = "-";
        // 
        // labelDefectCount
        // 
        labelDefectCount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelDefectCount.AutoSize = true;
        labelDefectCount.Location = new Point(230, 516);
        labelDefectCount.Name = "labelDefectCount";
        labelDefectCount.Size = new Size(102, 20);
        labelDefectCount.TabIndex = 9;
        labelDefectCount.Text = "Defect Count:";
        // 
        // labelDefectCountValue
        // 
        labelDefectCountValue.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        labelDefectCountValue.AutoSize = true;
        labelDefectCountValue.Font = new Font("Microsoft YaHei UI", 12F, FontStyle.Bold);
        labelDefectCountValue.Location = new Point(338, 511);
        labelDefectCountValue.Name = "labelDefectCountValue";
        labelDefectCountValue.Size = new Size(24, 27);
        labelDefectCountValue.TabIndex = 10;
        labelDefectCountValue.Text = "0";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(9F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 558);
        Controls.Add(labelDefectCountValue);
        Controls.Add(labelDefectCount);
        Controls.Add(labelResultValue);
        Controls.Add(labelResult);
        Controls.Add(numericMinArea);
        Controls.Add(labelMinArea);
        Controls.Add(numericThreshold);
        Controls.Add(labelThreshold);
        Controls.Add(buttonDetect);
        Controls.Add(buttonSelectImage);
        Controls.Add(pictureBoxProduct);
        MinimumSize = new Size(760, 520);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Biscuit Surface Defect Detection";
        ((System.ComponentModel.ISupportInitialize)pictureBoxProduct).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericThreshold).EndInit();
        ((System.ComponentModel.ISupportInitialize)numericMinArea).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
