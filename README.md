# HangRuiTube — U-Tube 折弯机 PLC 上位机（HMI）

基于 Prism 框架（Prism.DryIoc 9.0.537）开发的 WPF 折弯机触摸屏上位机程序，页面与布局严格参照《[UT08] Plc software user manual bis.pdf》（Eaton Leonard U-Tube Processing and Equipments PLC 软件使用手册）实现。默认显示语言为 **English**（面向美国客户），可通过顶栏地球按钮一键切换为 **中文**，支持全界面实时双语切换并持久化语言偏好。

## 运行环境

- .NET 10（Windows，`net10.0-windows`，WPF）
- Visual Studio 2022 / `dotnet build` / `dotnet run`
- 依赖包：`Prism.DryIoc`（含 `Prism.Wpf`、`Prism.Core`、`DryIoc`）

## 启动与构建

```powershell
dotnet build HangRuiWpfSolution3.slnx
dotnet run --project HangRuiTube/HangRuiTube.csproj
```

界面按 1280×960（4:3 工业触摸屏比例）设计，外层使用 `Viewbox` 等比缩放，适配不同分辨率窗口。

## 界面结构（与手册一致）

顶栏与底栏在每个页面均常驻：

- **上菜单栏**：Eaton Leonard 标志与日期时间；语言选择按钮（地球图标）与当前语言；运行模式下拉框（`Manu` / `Automatic` / `Homing`，选项随语言切换）；红色 PLC 报警横幅（点击跳转故障页）；蓝色最新报警信息行；黄色 `Reset Fault` 复位按钮。
- **下菜单栏**：`Main`、`Products Parameters`、`Manual Pneumatic and Roll`、`Manual Axis Table`、`Manual Axis Posmo`、`System`、`System Parameters` 共 7 个导航按钮，均带图标。

| 页面 | 手册章节 | 主要功能 |
| --- | --- | --- |
| Main | 第 8 页 | 折弯机与卸料平台设备示意图、安全门 1/2 状态（绿/蓝/红）、4 处急停状态、`Comm. FL` 通讯位（Ready to Send Tube / Allow to Send / Send Tube / Tube Receive） |
| Products Parameters | 第 9 页 | Loader / Bender / Table 三工位 Radius、Length、Row 参数，管件存在状态条，`VALID DATA` / `ERASE DATA`，自动模式数据传递说明 |
| Manual Pneumatic and Roll | 第 10 页 | 平台 #1、#2 的导向气缸（1&2 ~ 11&12）与对中气缸、夹钳开/合、折弯机与平台辊筒使能、两平台联合控制 |
| Manual Axis Table | 第 11–12 页 | 平台 #1 / #2 升降点动、目标/实际位置、驱动器与回零传感器/回零状态、回零及上料/接近上料/等待/低位定位；半自动区同时控制双平台 |
| Manual Axis Posmo | 第 13–14 页 | 固定腿与移动腿 V 支架（平台 1/2 共 4 区）前进/后退、位置与状态；半自动区半径输入、`Move to Bender Position` / `Move to Line Position` |
| Fault, Warning, System Message | 第 15–16 页 | 故障（红）、警告（橙）、系统信息（黄）三组列表，含编号、位置、时间、日期、内容；`History Alarm` 按钮 |
| Alarm History | 第 17 页 | 最近 1000 条报警历史与返回按钮 |
| System | 第 18 页 | `Clean Screen`、`Calibre Touch Screen`、`Light Test`、`Exit RunTime` |
| System Parameters | 第 19 页 | 密码保护；平台/Posmo 目标位置、CP1/CP2 IP 与端口通讯配置、管件存在检测使能、PLC 日期时间同步 |

## 双语支持

- 语言资源：`Resources/Strings.en.xaml`（默认）、`Resources/Strings.zh.xaml`；XAML 通过 `TranslationSource.Instance` 索引器绑定，报警数据行文本随语言切换自动刷新。
- 点击顶栏地球按钮在 English / 中文间切换，选择结果保存至 `%LOCALAPPDATA%\HangRuiTube\language.txt`。
- `TranslationSource` 在 XAML 设计器设计模式（Design Mode）下不解析 `pack://` URI，而是从 `App.xaml` 合并字典读取预览文本，避免设计器报 `XDG001 找不到资源`；运行时使用规范程序集 URI `pack://application:,,,/HangRuiTube;component/Resources/Strings.*.xaml` 加载。
- 日期/时间格式随语言切换：英文模式使用 `en-US`（`M/d/yyyy hh:mm:ss tt`，显示 `AM`/`PM`，`DatePicker` 显示 `M/d/yyyy` 不含星期），中文模式使用 `zh-CN`（`M/d/yyyy HH:mm:ss`）；通过 `TranslationSource.ApplyCulture()` 同步设置线程 `CurrentCulture`/`CurrentUICulture` 与主窗口 `Language`，使 `DatePicker`、报警列表时间与 `StringFormat` 全部本地化，避免英文模式下出现「星期三」「上午/下午」；切换语言时 `SystemParametersViewModel` 订阅 `LanguageChangedEvent` 强制刷新已打开的日期选择器。

## 权限与模拟 PLC 数据

- 系统参数页访问密码：`1234`（定义于 `Views/PasswordDialog.xaml.cs` 的 `PasswordDialog.DefaultPassword`，可按客户需求修改）。
- 项目当前使用 `IPlcService` / `AlarmService` 提供可交互的模拟 PLC 状态（安全门、急停、气压、通讯、气缸、辊筒、轴位置、报警列表等），便于演示与联调。后续接入真实 PLC 时，只需实现 `Infrastructure/IPlcService.cs` 并替换 `App.xaml.cs` 中的注册即可，界面与 ViewModel 无需改动。

## 项目结构

```text
HangRuiTube/
  App.xaml(.cs)               PrismApplication 引导、DI 注册、初始导航
  MainWindow.xaml(.cs)        Shell：上下菜单栏、内容区域、清洁/校准遮罩
  Infrastructure/
    PlcService.cs             IPlcService 及模拟 PLC 状态实现
    AlarmService.cs           IAlarmService，故障/警告/系统消息与 1000 条历史
    MachineModels.cs          轴、Posmo、工位、系统参数、报警条目模型
    TranslationSource.cs      中英文资源切换与持久化
    Converters.cs             状态灯、可见性等 WPF 转换器
    RegionNames.cs / Events.cs Prism 区域名、视图名与事件
  Resources/
    Strings.en.xaml / Strings.zh.xaml  双语字符串字典
    HmiStyles.xaml / Icons.xaml        工业 HMI 样式与矢量图标
  ViewModels/                 9 个页面 ViewModel（Prism DelegateCommand / EventAggregator）
  Views/                      9 个页面及密码对话框
```
