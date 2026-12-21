# 地平线5修改器（FH5 修改器）

《极限竞速：地平线5》单机辅助工具，Windows 桌面程序（C# / WPF / .NET 8 / x64），当前版本 **v0.1.0**。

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
- **手柄快捷键**：支持 Xbox / XInput 手柄，单键或组合键（如 LB+A），每项功能可选按下 / 双击 / 长按三种触发方式，与键盘热键并列使用
- **界面**：深色 / 浅色主题，左侧图标导航（Segoe MDL2 Assets），纯本地运行，无需登录或联网

完整条目与默认参数见 `src_decompiled/MA_FH5Trainer.features.json`。

## 运行要求

- Windows 10 / 11 x64
- [.NET 8 Desktop Runtime (x64)](https://dotnet.microsoft.com/download/dotnet/8.0)（单文件版本为框架依赖，未内置运行时）
- 以管理员身份运行（需要读写游戏进程内存）
- 先启动游戏并进入单人模式，再打开修改器附加到游戏进程

## 下载

在仓库的 **Releases** 页面下载最新版本：每个版本只提供**一个 `.zip`**，不单独提供 `.exe`。解压后运行其中的 `地平线5修改器.exe`。源码仓库本身不存放编译好的可执行文件。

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

在功能卡片上点击手柄键位捕获按钮，按下手柄按键（可按住修饰键组合，如 LB+A）即完成绑定；旁边的下拉框选择触发方式：按下（默认）、双击、长按。三种触发方式互不冲突，同一基础组合可分别绑定不同功能。

## 目录结构

```
FH5修改器_v0.1.0/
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
```

## 版本号约定

- 版本号格式 `0.x.y`：小更新递增末位（如 `v0.1.1`），较大更新递增中位并末位归零（如 `v0.2.0`）。
- 每次发版同步更新：文件夹名、`Properties/AssemblyInfo.cs` 的程序集版本、各 `InitializeComponent` 的 pack URI 版本、`.baml` 头部的程序集版本（并重打 `MA_FH5Trainer.g.resources`），以及界面显示的版本号。
