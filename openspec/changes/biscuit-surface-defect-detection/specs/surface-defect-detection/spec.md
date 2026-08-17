# Spec: 饼干表面瑕疵检测

## ADDED Requirements

### Requirement: 图片选择与显示

系统 SHALL 允许用户从本地选择饼干图片，并在界面中显示所选图片。

#### Scenario: 用户选择支持的饼干图片格式

- GIVEN 用户打开 WinForms 应用
- WHEN 用户点击“选择图片”并选择 JPG、JPEG、PNG 或 BMP 图片
- THEN 系统 SHALL 在界面中显示该图片
- AND 系统 SHALL 保存当前图片用于后续检测

#### Scenario: 图片读取失败

- GIVEN 用户选择了无法读取或损坏的图片文件
- WHEN 系统尝试加载图片
- THEN 系统 SHALL 给出明确错误提示
- AND 系统 SHALL 不崩溃

### Requirement: 检测参数调整

系统 SHALL 提供 Threshold 与 MinDefectArea 两个可调整参数，并在每次检测时读取最新参数。

#### Scenario: 用户调整二值化阈值

- GIVEN 用户已选择图片
- WHEN 用户修改 Threshold 后点击“开始检测”
- THEN 系统 SHALL 使用最新 Threshold 执行二值化

#### Scenario: 用户调整最小缺陷面积

- GIVEN 用户已选择图片
- WHEN 用户修改 MinDefectArea 后点击“开始检测”
- THEN 系统 SHALL 使用最新 MinDefectArea 过滤候选缺陷

#### Scenario: 参数非法

- GIVEN MinDefectArea 小于或等于 0
- WHEN 用户点击“开始检测”
- THEN 系统 SHALL 阻止检测
- AND 系统 SHALL 给出参数非法提示

### Requirement: 图像预处理

系统 SHALL 对输入饼干图片执行基础预处理，以支持深色瑕疵区域检测。

#### Scenario: 开始检测

- GIVEN 用户已选择有效图片
- WHEN 用户点击“开始检测”
- THEN 系统 SHALL 将图片灰度化
- AND 系统 SHALL 对灰度图执行高斯滤波
- AND 系统 SHALL 使用 Threshold 执行二值化

### Requirement: 缺陷识别与面积过滤

系统 SHALL 基于二值化结果查找候选轮廓，并使用面积阈值过滤小噪点。

#### Scenario: 检测明显黑点、烤焦斑或污渍

- GIVEN 饼干图片中存在明显黑点、烤焦斑或污渍类深色区域
- WHEN 系统执行轮廓检测
- AND 候选区域面积大于或等于 MinDefectArea
- THEN 系统 SHALL 将该区域计为潜在瑕疵

#### Scenario: 过滤小噪点

- GIVEN 图片中存在非常小的噪点
- WHEN 噪点区域面积小于 MinDefectArea
- THEN 系统 SHALL 忽略该区域
- AND 系统 SHALL 不将其计入 Defect Count

### Requirement: 缺陷可视化

系统 SHALL 在结果图片中标记检测到的饼干表面瑕疵区域。

#### Scenario: 缺陷被检测到

- GIVEN 系统检测到一个或多个瑕疵区域
- WHEN 系统生成检测结果
- THEN 系统 SHALL 在结果图片中用矩形框标记每个瑕疵区域
- AND 用户 SHALL 能直观看到算法检测位置

### Requirement: 缺角检测

系统 SHALL 能识别饼干外形上明显缺失一块的缺角异常。

#### Scenario: 正常圆形饼干不应判定缺角

- GIVEN 输入饼干主体外形完整
- WHEN 系统执行缺角检测
- THEN 系统 SHALL 不将完整外形计为缺角瑕疵

#### Scenario: 饼干存在明显缺角

- GIVEN 输入饼干外形存在明显缺失区域
- WHEN 系统执行缺角检测
- THEN 系统 SHALL 将该外形异常计为瑕疵
- AND 系统 SHALL 在结果图片中框选外形异常区域

### Requirement: OK / NG 判定

系统 SHALL 根据缺陷数量输出 OK / NG 判定。

#### Scenario: 正常饼干

- GIVEN 输入饼干图片无明显黑点、烤焦斑、污渍或缺角
- WHEN 系统完成检测
- THEN 系统 SHALL 显示 Result = OK
- AND 系统 SHALL 显示 Defect Count = 0

#### Scenario: 存在深色瑕疵

- GIVEN 输入饼干图片包含明显黑点、烤焦斑或污渍
- WHEN 系统完成检测
- THEN 系统 SHALL 显示 Result = NG
- AND 系统 SHALL 显示 Defect Count > 0

#### Scenario: 存在缺角

- GIVEN 输入饼干图片包含明显缺角
- WHEN 系统完成检测
- THEN 系统 SHALL 显示 Result = NG
- AND 系统 SHALL 显示 Defect Count > 0

### Requirement: 未选择图片处理

系统 SHALL 在未选择图片时阻止检测并提示用户。

#### Scenario: 用户直接点击开始检测

- GIVEN 用户尚未选择图片
- WHEN 用户点击“开始检测”
- THEN 系统 SHALL 提示“请先选择图片”
- AND 系统 SHALL 不崩溃

### Requirement: UI 与视觉算法解耦

系统 SHALL 保持 WinForms UI 与 OpenCvSharp 视觉算法解耦。

#### Scenario: UI 调用检测器

- GIVEN MainForm 已读取图片和检测参数
- WHEN 用户开始检测
- THEN MainForm SHALL 调用 DefectDetector
- AND DefectDetector SHALL 返回 DetectionResult
- AND DefectDetector SHALL 不直接操作 WinForms 控件
