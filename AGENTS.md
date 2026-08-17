# AGENTS.md

本项目是用于面试展示的饼干表面瑕疵检测 Demo，优先完成可运行、可展示、可解释的 C# WinForms MVP。

## 长期开发规则

- 使用 C# / .NET / WinForms / Visual Studio / NuGet。
- 视觉算法使用 OpenCvSharp，不引入未批准的新视觉框架。
- UI 和 Vision Logic 必须解耦；WinForms 只负责交互和展示，OpenCvSharp 处理集中在 Vision 模块。
- 第一版只检测饼干表面明显黑点 / 烤焦斑 / 污渍类深色瑕疵，以及明显缺角，并输出 OK / NG。
- 优先完成 MVP，避免过度设计、复杂设计模式、多项目拆分和不必要的工程化。
- 不主动增加深度学习、工业相机 SDK、PLC、数据库、Web 前端、WPF、MAUI、Docker、云服务等范围外技术。
- 修改完成后必须保证项目能够 Build；实现阶段应使用样本图片手动验收 OK、NG、小噪点、参数调整和未选择图片场景。

## 当前阶段

- 当前阶段仅允许 OpenSpec Planning：项目 Context、Proposal、Specs、Design、Tasks。
- 未经用户明确确认“开始开发”或要求执行 OpenSpec apply，不创建 WinForms 业务代码、不安装业务依赖、不实现检测算法。
