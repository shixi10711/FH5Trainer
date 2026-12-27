# 地平线5修改器（FH5 修改器）

《极限竞速：地平线5》单机辅助工具，Windows 桌面程序（C# / WPF / .NET 8 / x64），当前版本 **v0.1.7**。

> **声明**
> - 仅供个人单机娱乐及学习 WPF 开发使用，请勿用于商业用途。
> - 在《地平线5》线上模式（联机漫游、排位等）使用第三方修改工具有账号封禁风险，请自行判断。
> - 本项目为个人维护的非官方工具，与 Microsoft / Turn 10 / Playground Games 无关；游戏及相关素材版权归各自权利人所有。

## 功能特色

- **车包与雷达**：游戏内雷达 / 地图标记车包位置，无需打开大地图
- **车辆车库**：车展显示全部车辆、车辆与升级免费、车库整理
- **驾驶物理**：速度控制、加速度、重力、超级刹车、无水阻力、穿墙，以及 **跳跃**（上限 50，长按热键可在落地瞬间连续起跳）
- **资源进度**：即时添加货币与点数、抽奖、技能点、免费服装等
- **赛事挑战**：冻结计时与 AI、漂移 / 测速 / 危险标志分数倍率
- **外观摄影**：发光车漆、相机偏移、拍照参数、拍照穿墙
- **世界探索**：天气、手动时间、太阳光、瞬移、无人机高度倍率、移除建造上限
- **手柄快捷键**：支持 Xbox / XInput 手柄，绑定单个按键，按下即触发，与键盘热键并列使用
- **界面**：深色 / 浅色主题，左侧图标导航（Segoe MDL2 Assets），纯本地运行，无需登录或联网

完整条目与默认参数见 `src_decompiled/MA_FH5Trainer.features.json`。

## 运行要求

- Windows 10 / 11 x64
- [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)（单文件版本为框架依赖，未内置运行时）
- 以管理员身份运行（需要读写游戏进程内存）
- 先启动游戏并进入单人模式，再打开修改器附加到游戏进程

## 下载

在仓库的 **Releases** 页面下载最新版本：每个版本只提供**一个 `.zip`**，不单独提供 `.exe`。解压后运行其中的 `地平线5修改器.exe`。源码仓库本身不存放编译好的可执行文件。

## Windows 安全中心提示

从 GitHub 下载并运行 `地平线5修改器.exe` 时，Windows 安全中心 / SmartScreen 可能弹出“Windows 已保护你的电脑”之类的蓝色警告。

- 本仓库提供的文件**不含病毒、木马或任何恶意代码**，发布包由本仓库源码直接编译生成，可对照下方「从源码构建」自行核验。
- 出现警告的原因是：可执行文件未购买商业代码签名证书，且修改器需要读写游戏进程内存，容易触发 SmartScreen 的声誉误报。
- 如仍有疑虑，可先用 Windows Defender 或第三方杀毒软件扫描，也可将文件上传到 VirusTotal 查验；确认来源为本仓库后，在警告页点击「更多信息」→「仍要运行」即可正常使用。

## 关于速度控制的最高车速

开启「速度控制」并长按快捷键加速时，车辆表显速度最高约 **720 km/h**（约 447 mph），这是**正常现象，不是功能失效或设置错误**：

- 游戏物理层对车速有约 200 m/s（即 720 km/h）的硬上限；无论「速度上限」数值填得多大，达到该速度后都会被游戏本身钳制。
- 界面中的「速度上限」是允许继续加速的阈值（单位为 mph），并非目标车速；「强度」决定加速幅度。调高这两项可以让车辆更快接近上限，但不会突破 720 km/h。

## 从源码构建

```bat
cd src_decompiled
dotnet build
```

- 调试版输出：`src_decompiled\bin\Debug\net8.0-windows\MA_FH5Trainer.exe`
- 发布单文件版：

```bat
cd src_decompiled
dotnet publish -c Release -r win-x64 --self-contained false ^
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:EnableCompressionInSingleFile=false -o publish_out
```

项目依赖 `libs\` 下的 36 个依赖程序集，以及通过 `ProjectReference` 引用的 `tools\SocksAuthStub`（编译为 `SocksAuth.Managed.dll`）。构建产物（`bin/`、`obj/`、`publish_out/`）已在 `.gitignore` 中排除。

## 手柄热键用法

在功能卡片上点击「绑定手柄按键」，按下手柄上的单个按键即完成绑定；按下触发，同一按键只能绑定一个功能；点「清除手柄」取消绑定。仅当游戏窗口在前台时生效；精英手柄背键（P1–P4）需先在 Xbox 配件 App 中映射为标准按键（如 LB、LS）后才可使用。

## 目录结构

```
FH5修改器_v0.1.7/
├─ src_decompiled/                    主程序源码（net8.0-windows，x64，WPF）
│  ├─ MA_FH5Trainer.csproj            工程文件
│  ├─ MA_FH5Trainer.g.resources       打包的 WPF 资源（BAML 界面、图标、图片）
│  ├─ MA_FH5Trainer.features.json     功能清单与默认参数
│  ├─ MA_FH5Trainer.Cheats*/          内存修改（AOB 扫描、远程代码洞）
│  ├─ MA_FH5Trainer.CarPack/          车包雷达与游戏内覆盖层
│  ├─ MA_FH5Trainer.Resources.Keybinds/  全局键盘热键与手柄热键
│  ├─ MA_FH5Trainer.Views*/、ViewModels*/ 界面与页面逻辑
│  └─ views/、controls/、resources/、carpack/  BAML 与静态资源
├─ libs/                              依赖程序集（36 个 DLL）
├─ tools/
│  ├─ SocksAuthStub/                  内存写入 / 还原层（生成 SocksAuth.Managed.dll）
│  └─ BamlPack/                       资源包重打包小工具
├─ .gitignore
└─ README.md

