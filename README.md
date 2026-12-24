# CloseInventoryFix

空洞骑士物品栏应急关闭 · 1.0.0

物品栏卡住时，长按手柄 **B** 或键盘 **F9** 约 1.2 秒。模组解除本次关闭限制并发送游戏原生 CLOSE 事件。每次长按只触发一次，松开后可重试。

仅在物品栏处于 Opened 状态且游戏窗口有焦点时生效。不会强制退出剧情或加载画面，也不会持续修改关闭开关。可以独立安装，无需传送或光标模组。

## 安装

目标环境为 Windows 版 Hollow Knight 1.5.78.11833，Modding API 77。请先安装兼容的 Modding API。退出游戏后，将 [CloseInventoryFix.dll](https://github.com/EastsCloud/hollow-knight-close-inventory-fix/raw/refs/heads/main/CloseInventoryFix.dll) 放到以下位置，重新启动游戏。

`hollow_knight_Data/Managed/Mods/CloseInventoryFix/CloseInventoryFix.dll`

## 编译

在 Windows PowerShell 中进入源码目录，运行下方命令。替换成本机的 Managed 目录。

```powershell
.\build.ps1 -Managed 'D:\Games\Hollow Knight\hollow_knight_Data\Managed'
```

项目只包含模组本身，游戏及依赖程序集请从本机安装目录引用。
