# ScreenLamp

A lightweight Windows utility that turns the upper part of your monitor into a customizable light source for reading, writing, and studying in the dark.

## Features

- Clean, borderless light panel
- Always-on-top window
- Adjustable panel height and brightness
- Four color temperature presets
- Global keyboard shortcuts
- Toggleable on-screen shortcut guide
- System tray controls
- Persistent settings
- No third-party dependencies

## Keyboard shortcuts

| Shortcut | Action |
| --- | --- |
| Ctrl + Alt + L | Toggle lamp |
| Ctrl + Alt + Up | Decrease height |
| Ctrl + Alt + Down | Increase height |
| Ctrl + Alt + Right | Increase brightness |
| Ctrl + Alt + Left | Decrease brightness |
| Ctrl + Alt + H | Toggle shortcuts |

## Installation

1. Install the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) if needed.
2. Download [ScreenLamp.exe](https://github.com/thereisnouser/screen-lamp/releases/latest/download/ScreenLamp.exe).
3. Run the executable.

No installation required.

## Build from source

Requires the .NET 8 SDK.

```powershell
dotnet build
```

## Publish

```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -o ./publish
```

## Technology

- C#
- .NET 8
- Windows Forms
- Windows API

## License

[MIT](LICENSE)

