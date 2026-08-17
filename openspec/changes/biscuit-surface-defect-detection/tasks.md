# Tasks: 饼干表面瑕疵检测 Demo

## MVP Critical Path

以下任务是半天内必须完成的最小关键路径：

- [ ] 1. 初始化 C# WinForms 项目。
- [ ] 2. 配置 OpenCvSharp NuGet 依赖。
- [ ] 3. 建立基础 WinForms UI。
- [ ] 4. 实现图片选择和显示。
- [ ] 5. 创建 DetectionParameters。
- [ ] 6. 创建 DetectionResult。
- [ ] 7. 创建 DefectDetector。
- [ ] 8. 实现灰度化、高斯滤波、二值化预处理。
- [ ] 9. 实现轮廓检测与面积过滤。
- [ ] 10. 实现缺角检测。
- [ ] 11. 实现缺陷矩形框绘制。
- [ ] 12. 实现 OK / NG 判定。
- [ ] 13. UI 接入 DefectDetector 并显示 Result / Defect Count。
- [ ] 14. 增加 Threshold / MinDefectArea 参数读取。
- [ ] 15. 使用饼干 OK / NG / 小噪点 / 缺角样本手动验收。
- [ ] 16. Build 并确认 Visual Studio 可运行。

## Implementation Tasks

- [ ] 1. 初始化单项目 WinForms Solution
  - 创建 `IndustrialDefectDetection.sln`。
  - 创建 WinForms 项目 `IndustrialDefectDetection`。
  - 保持 Visual Studio 默认结构，不做多项目拆分。

- [ ] 2. 配置 OpenCvSharp
  - 通过 NuGet 添加 OpenCvSharp 运行所需包。
  - 确认 Windows + Visual Studio 环境可以 Restore、Build、Run。

- [ ] 3. 建立基础 UI
  - 在 `MainForm` 中添加 PictureBox、选择图片按钮、开始检测按钮、Threshold 输入、Min Area 输入、Result Label、Defect Count Label。
  - UI 只服务展示和操作，不追求复杂美化。

- [ ] 4. 实现图片选择和原图显示
  - 支持 JPG、JPEG、PNG、BMP 饼干图片。
  - 选择后保存当前图片路径。
  - 在 PictureBox 中显示饼干图片。

- [ ] 5. 创建 `Vision/DetectionParameters.cs`
  - 包含 `Threshold`。
  - 包含 `MinDefectArea`。
  - 作为 UI 和检测算法之间的参数对象。

- [ ] 6. 创建 `Vision/DetectionResult.cs`
  - 包含 `IsOk`。
  - 包含 `DefectCount`。
  - 包含 `Defects`。
  - 包含 `ResultImage`。

- [ ] 7. 创建 `Vision/DefectDetector.cs`
  - 提供 `Detect(Mat image, DetectionParameters parameters)` 入口。
  - 内部封装预处理、检测、绘制和结果生成。

- [ ] 8. 实现图像预处理
  - 将原图转换为灰度图。
  - 使用高斯滤波降低噪声。
  - 使用 Threshold 进行二值化。

- [ ] 9. 实现轮廓检测和面积过滤
  - 使用 FindContours 获取候选区域。
  - 使用 ContourArea 计算面积。
  - 忽略面积小于 MinDefectArea 的区域。

- [ ] 10. 实现瑕疵可视化
  - 对保留瑕疵计算 BoundingRect。
  - 在结果图片上绘制矩形框。
  - 确保用户可以直观看到饼干表面瑕疵位置。

- [ ] 11. 实现缺角检测
  - 分割饼干主体轮廓。
  - 获取最大外轮廓。
  - 使用外接圆估算完整饼干面积。
  - 使用主体轮廓面积 / 外接圆面积比例判断明显缺角。
  - 缺角时在结果图上框选饼干主体异常区域。

- [ ] 12. 实现 OK / NG 判定
  - DefectCount == 0 时返回 OK。
  - DefectCount > 0 时返回 NG。
  - UI 显示 Result 与 Defect Count。

- [ ] 13. 实现必要异常处理
  - 未选择图片时提示用户。
  - 图片读取失败时提示用户。
  - 参数非法时阻止检测并提示。

- [ ] 14. 准备测试样本目录
  - 创建 `Samples/ok/`。
  - 创建 `Samples/ng/`。
  - 放入少量能稳定展示 OK / NG / 缺角 NG 的饼干样本图片。

- [ ] 15. 编写 README
  - 说明项目是什么。
  - 说明技术栈。
  - 说明功能。
  - 说明 Visual Studio 打开 Solution、Restore NuGet Packages、Build、Run。
  - 简述 Gray → Gaussian Blur → Threshold → Contour Detection → Area Filter → Defect Visualization。

- [ ] 16. Build + 手动验收
  - 验收正常饼干图片输出 OK。
  - 验收饼干瑕疵图片输出 NG 并框选瑕疵。
  - 验收缺角饼干图片输出 NG 并框选外形异常区域。
  - 验收小噪点被 MinDefectArea 过滤。
  - 验收参数调整后重新检测使用最新参数。
  - 验收未选择图片不会崩溃。

## Deferrable Tasks

以下任务可延期，不影响核心 Demo：

- 增加更多测试样本图片。
- 优化 UI 视觉细节。
- 增加 README 截图。
- 增加更细的参数说明。
- 增加更多饼干瑕疵类型说明。
