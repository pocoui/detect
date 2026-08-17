# Design: 饼干表面瑕疵检测 Demo

## Overview

系统采用单一 WinForms 应用，使用 OpenCvSharp 执行基础机器视觉处理。设计目标是保持结构清晰但不过度工程化，让面试展示时能够解释饼干图片输入、参数、检测算法和 OK / NG 判定之间的关系。

核心依赖方向：

```text
MainForm
   ↓
DefectDetector
   ↓
OpenCvSharp
```

## Components

### MainForm

职责：

- 提供选择饼干图片、开始检测、参数输入和结果展示控件。
- 显示原始饼干图片或检测后的结果图片。
- 从 UI 读取 Threshold 与 MinDefectArea，构造 DetectionParameters。
- 调用 DefectDetector.Detect。
- 根据 DetectionResult 显示 Result 与 Defect Count。
- 对未选择图片、图片读取失败、参数非法给出用户提示。

MainForm 不应承载大量 OpenCvSharp 处理逻辑。

### DetectionParameters

职责：

- 集中管理检测参数。
- 至少包含 Threshold 与 MinDefectArea。
- 避免算法中散落 80、30 等 Magic Number。

### DetectionResult

职责：

- 表示一次检测的结构化结果。
- 至少包含 IsOk、DefectCount、Defects、ResultImage。
- 由 UI 根据该结果决定如何展示，不让视觉算法直接操作 WinForms 控件。

### DefectDetector

职责：

- 封装 OpenCvSharp 视觉处理流程。
- 对外提供简单入口：

```csharp
DetectionResult Detect(Mat image, DetectionParameters parameters);
```

- 内部完成预处理、深色瑕疵检测、缺角检测、绘制和结果生成。

## Vision Pipeline

```text
Image
↓
Gray
↓
GaussianBlur
↓
Threshold
↓
FindContours
↓
ContourArea Filter
↓
BoundingRect
↓
Draw Rectangle
↓
OK / NG
```

处理策略：

- 灰度化降低处理复杂度。
- 高斯滤波减少噪点，降低误检测。
- 二值化分离饼干表面深色瑕疵区域与正常区域。
- 轮廓检测获取候选瑕疵区域。
- 面积过滤剔除小噪点。
- Bounding Rectangle 用于瑕疵结果可视化。
- DefectCount == 0 判定 OK，否则判定 NG。

## Missing Corner Detection

缺角检测使用一条独立的轻量形状检测逻辑，不替代现有深色瑕疵检测：

```text
Image
↓
Gray
↓
Threshold for biscuit body
↓
Find largest contour
↓
Minimum enclosing circle
↓
Contour area / circle area ratio
↓
Ratio too low => Missing Corner
```

策略：

- 将饼干主体从浅色背景中分割出来。
- 取最大外轮廓作为饼干主体。
- 用最小外接圆估计完整圆形饼干面积。
- 当主体轮廓面积相对外接圆面积明显偏低时，认为存在明显缺角。
- 缺角第一版只检测“明显缺失一块”的外形异常，不做细小边缘破损分析。

## Resource Management

OpenCvSharp 的 Mat 等对象涉及非托管资源。实现阶段应使用清晰的 using / Dispose 管理临时 Mat 生命周期，但不引入复杂资源管理框架。

## Error Handling

仅处理 Demo 必需异常：

- 未选择图片时点击开始检测：提示“请先选择图片”。
- 图片读取失败：提示明确错误信息。
- MinDefectArea <= 0 或参数非法：阻止检测并提示。

## Deferred Design

以下内容不进入第一版设计：

- 多算法策略切换。
- 裂纹、尺寸测量、颜色均匀度分析。
- 相机采集接口。
- 数据持久化。
- 复杂日志、全局异常框架或依赖注入容器。
- 深度学习模型加载或推理。
