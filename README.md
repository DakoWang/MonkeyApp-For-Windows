# MonkeyApp for Windows
灵感来自 [MonkeyApp](https://github.com/Scorcsoft/MonkeyApp)。当前版本已使用 .NET WPF 重构~~当然本README也是vibe的~~。

## 运行效果

状态栏会显示剩余工作时间、完成进度和当前已赚¥：
![状态栏预览](docs/images/taskbar-preview.png)

示例文本：
```text
07:15:51 | 39.46% | ¥197.32
```

## 环境要求

- Windows 10 或更高版本
- .NET 10 Desktop Runtime，或安装 .NET 10 SDK
- 支持 WPF 的 Windows 桌面环境

项目目标框架为 `net10.0-windows`，项目文件为 `TaskbarDataDemo.csproj`。
## 配置

程序从自身所在目录读取 `config.json`。运行时通常位于：
```text
bin\Debug\net10.0-windows\config.json
```

示例配置：

```json
{
  "workStart": "09:00",
  "workEnd": "21:00",
  "dailySalary": 100.00,
  "textColor": "#000000"
}
```

字段说明：

| 字段 | 类型 | 说明 | 示例 |
| --- | --- | --- | --- |
| `workStart` | 字符串 | 上班时间，使用 24 小时制 `HH:mm` | `09:00` |
| `workEnd` | 字符串 | 下班时间，必须晚于上班时间 | `21:00` |
| `dailySalary` | 数字 | 当天日薪，必须大于或等于 `0` | `100.00` |
| `textColor` | 字符串 | 状态栏文字颜色，支持 WPF 颜色格式 | `#000000` |

修改配置后重新启动程序即可生效。发布版本中，请修改与 `TaskbarDataDemo.exe` 同目录的 `config.json`。

注意：当前版本要求 `workEnd` 晚于 `workStart`，暂不支持跨午夜班次。例如 `22:00` 到次日 `06:00` 会被判定为无效配置。

## 从源码运行

在项目根目录执行：

```powershell
dotnet restore
dotnet run
```

也可以先构建再运行：

```powershell
dotnet build -c Debug
& ".\bin\Debug\net10.0-windows\TaskbarDataDemo.exe"
```

## 退出程序

有三种退出方式：

1. 右键点击任务栏中的状态栏文字，选择 `Exit`。
2. 如果程序从 PowerShell 或命令提示符启动，按 `Ctrl+C`。
3. 在任务管理器中结束 `TaskbarDataDemo.exe` 进程。

## 实现说明

- UI 使用 WPF 实现。
- 使用 `DispatcherTimer` 每 250 毫秒更新显示内容。
- 使用另一个定时器每 1.5 秒重新计算窗口位置。
- 通过 Win32 API 查找 Windows 任务栏和 `TrayNotifyWnd` 通知区域。
- 使用无边框、透明、置顶窗口覆盖在任务栏上方。
- 配置通过 `System.Text.Json` 读取，并在启动时校验时间、薪资和文字颜色。
- `Program.cs` 注册终端 `Ctrl+C` 处理，退出时调用 WPF 应用的关闭流程。

## 当前限制

- 仅支持 Windows 任务栏，不支持 macOS 或 Linux。
- 当前没有图形化设置页面，需要手动编辑 `config.json`。
- 当前不支持跨午夜班次。
- 当前只定位主任务栏，不处理多显示器上的其他任务栏。
- 任务栏布局由 Windows 管理；如果使用第三方任务栏增强工具，自动定位可能需要通过右键菜单手动刷新。

## 项目结构

```text
Program.cs              程序入口、配置加载和 Ctrl+C 退出处理
TaskbarDataWindow.cs    WPF 状态栏窗口、计时器和显示内容
NativeMethods.cs        Windows 任务栏定位相关的 Win32 API
WorkdaySettings.cs      config.json 读取和配置校验
TaskbarDataDemo.csproj  .NET WPF 项目文件
config.json             运行时配置文件
docs/images/            README 使用的效果图
```
