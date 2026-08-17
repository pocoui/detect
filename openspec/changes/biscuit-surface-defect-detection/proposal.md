# Proposal: 饼干表面瑕疵检测 Demo

## Why

本项目用于工业软件 / 机器视觉岗位面试展示。目标是在半天左右完成一个可以运行、可以展示、可以解释、代码结构清晰的食品外观视觉 PoC，重点体现 C#、Visual Studio、WinForms、OpenCvSharp 和基础图像处理能力。

该 Demo 不追求生产级食品质检效果，也不引入复杂算法。核心价值是以饼干表面黑点 / 烤焦斑 / 污渍检测和明显缺角检测为场景，跑通从图像输入到图像预处理、特征提取、瑕疵检测、结果判定和瑕疵可视化的完整基础链路。

## What

第一版实现以下能力：

- 本地选择饼干图片，并在 WinForms 界面显示。
- 使用 OpenCvSharp 完成灰度化、高斯滤波、二值化和轮廓检测。
- 使用轮廓面积过滤噪声，识别饼干表面明显黑点 / 烤焦斑 / 污渍类深色瑕疵。
- 使用饼干主体轮廓完整性判断明显缺角。
- 在结果图片中用矩形框标记检测到的瑕疵区域。
- 计算瑕疵数量，并根据 DefectCount 输出 OK / NG。
- 提供 Threshold 与 MinDefectArea 两个简单可调参数。
- 处理未选择图片、图片读取失败和非法参数等 Demo 必需异常。

## Scope

第一版范围仅覆盖本地图片检测流程：

- 图片格式：JPG、JPEG、PNG、BMP 等常见格式。
- UI 控件：PictureBox、Button、Label、NumericUpDown / TextBox。
- 检测对象：饼干表面明显黑点 / 烤焦斑 / 污渍等深色瑕疵，以及明显缺角。
- 算法流程：Gray → GaussianBlur → Threshold → FindContours → ContourArea Filter → BoundingRect → Draw Rectangle。
- 架构边界：MainForm 调用 DefectDetector，DefectDetector 使用 OpenCvSharp 并返回 DetectionResult。

## Non-goals

本次明确不做：

- 深度学习、YOLO、CNN、模型训练、ONNX、TensorRT。
- HALCON、VisionPro、工业相机 SDK、海康 / Basler SDK。
- PLC、Modbus、OPC UA、TCP 设备通信。
- 数据库、SQLite、SQL Server、用户系统、登录系统。
- Python、Streamlit、WPF、MAUI、ASP.NET、Web 前端、React、Vue。
- Docker、微服务、云服务、复杂日志系统、复杂依赖注入框架。
- 复杂设计模式、过度抽象、多项目解决方案拆分。
- 裂纹、尺寸测量、颜色均匀度、异物分类等复杂食品质检能力。

## MVP Critical Path

WinForms → 选择饼干图片 → OpenCvSharp → DefectDetector → 深色瑕疵检测 + 缺角检测 → 瑕疵框 → OK / NG。
