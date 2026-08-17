# 饼干表面瑕疵检测 Demo

这是一个用于工业软件 / 机器视觉岗位面试展示的最小 Demo。项目以饼干外观检测为业务场景，目标不是生产级食品质检系统，而是用 C# WinForms 和 OpenCvSharp 跑通基础机器视觉链路。

## 技术栈

- C#
- .NET
- WinForms
- OpenCvSharp
- Visual Studio
- NuGet

## 功能

- 本地图片导入
- 原始图片 / 检测结果显示
- Threshold 参数调整
- Min Defect Area 参数调整
- 饼干表面黑点 / 烤焦斑 / 污渍类深色瑕疵检测
- 缺陷矩形框标记
- 缺陷数量统计
- OK / NG 判定

## 如何运行

### 方式一：Visual Studio 运行

1. 使用 Visual Studio 打开 `IndustrialDefectDetection.sln`。
2. Restore NuGet Packages。
3. Build Solution。
4. Run `IndustrialDefectDetection`。
5. 点击“选择图片”，可使用 `IndustrialDefectDetection/Samples/ok` 或 `IndustrialDefectDetection/Samples/ng` 中的样本图片。
6. 点击“开始检测”查看结果。

推荐先测试这张饼干瑕疵样本：

```text
IndustrialDefectDetection/Samples/ng/ng_biscuit_burn_spot_01.png
```

### 方式二：命令行运行

如果当前机器没有系统级 .NET SDK，可以使用项目本地的 `.dotnet` SDK：

```powershell
cd D:\expore
$env:DOTNET_CLI_HOME="D:\expore\.dotnet_home"
D:\expore\.dotnet\dotnet.exe run --project D:\expore\IndustrialDefectDetection\IndustrialDefectDetection.csproj
```

构建项目：

```powershell
cd D:\expore
$env:DOTNET_CLI_HOME="D:\expore\.dotnet_home"
D:\expore\.dotnet\dotnet.exe build D:\expore\IndustrialDefectDetection.sln
```

运行测试：

```powershell
cd D:\expore
$env:DOTNET_CLI_HOME="D:\expore\.dotnet_home"
D:\expore\.dotnet\dotnet.exe test D:\expore\IndustrialDefectDetection.sln
```

## 算法流程

```text
Image
↓
Gray
↓
Gaussian Blur
↓
Threshold
↓
Contour Detection
↓
Area Filter
↓
Defect Visualization
↓
OK / NG
```

第一版只检测饼干表面明显黑点 / 烤焦斑 / 污渍类深色瑕疵。若 `DefectCount == 0`，结果为 OK；若 `DefectCount > 0`，结果为 NG。

## 项目结构

```text
IndustrialDefectDetection/
├── MainForm.cs
├── MainForm.Designer.cs
├── Program.cs
├── Vision/
│   ├── DefectDetector.cs
│   ├── DetectionParameters.cs
│   └── DetectionResult.cs
└── Samples/
    ├── ok/
    └── ng/
```

UI 负责交互和结果展示，`Vision` 模块负责 OpenCvSharp 检测逻辑。当前算法适合演示明显深色瑕疵检测，不覆盖缺角、裂纹、尺寸测量、颜色均匀度等更复杂的食品质检能力。
