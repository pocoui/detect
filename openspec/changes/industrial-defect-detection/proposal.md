# Proposal: 工业产品表面缺陷检测 Demo

## Why

本项目用于工业软件 / 机器视觉岗位面试展示。目标是在半天左右完成一个可以运行、可以展示、可以解释、代码结构清晰的工业视觉 PoC，重点体现 C#、Visual Studio、WinForms、OpenCvSharp 和基础图像处理能力。

该 Demo 不追求生产级机器视觉效果，也不引入复杂算法。核心价值是跑通从图像输入到图像预处理、特征提取、缺陷检测、结果判定和缺陷可视化的完整基础链路。

## What

第一版实现以下能力：

- 本地选择产品图片，并在 WinForms 界面显示。
- 使用 OpenCvSharp 完成灰度化、高斯滤波、二值化和轮廓检测。
- 使用轮廓面积过滤噪声，识别明显黑点 / 污渍类深色缺陷。
- 在结果图片中用矩形框标记检测到的缺陷区域。
- 计算缺陷数量，并根据 DefectCount 输出 OK / NG。
- 提供 Threshold 与 MinDefectArea 两个简单可调参数。
- 处理未选择图片、图片读取失败和非法参数等 Demo 必需异常。

## Scope

第一版范围仅覆盖本地图片检测流程：

- 图片格式：JPG、JPEG、PNG、BMP 等常见格式。
- UI 控件：PictureBox、Button、Label、NumericUpDown / TextBox。
- 检测对象：明显黑点 / 污渍等深色表面缺陷。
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

## MVP Critical Path

WinForms → 选择图片 → OpenCvSharp → DefectDetector → 灰度化 → 滤波 → 二值化 → 轮廓检测 → 面积过滤 → 缺陷框 → OK / NG。
