# VibeWallpaper

A Windows live-wallpaper starter built with .NET 8, WinForms and WebView2.

## Features
- MP4 / WebM video wallpapers from local files.
- Built-in animated 3D-style starfield scene (Canvas/WebGL-free fallback).
- Windows 11-inspired Fluent-style control panel.
- Quality presets: Low, Medium, High, Ultra and 4K.
- Wallpaper renderer attaches to the desktop WorkerW layer, behind desktop icons.
- Single Inno Setup installer definition.

## Requirements
- Windows 10/11 x64.
- .NET 8 SDK to build.
- Microsoft Edge WebView2 Runtime (normally present on current Windows 11 systems).
- Inno Setup 6 to build the installer.

## Build
1. Install the .NET 8 SDK and WebView2 Runtime.
2. Run `dotnet restore`.
3. Run `dotnet publish -c Release -r win-x64 --self-contained true`.
4. To create the installer, open `installer/VibeWallpaper.iss` in Inno Setup 6 and compile it after publishing.

The published application is placed under `bin/Release/net8.0-windows/win-x64/publish`.

## Notes
- The 4K preset selects the highest rendering profile; it does not upscale source video or create true 4K media.
- Video decoding and supported codecs depend on the installed WebView2 runtime and Windows codecs.
- This is an initial source release. Multi-monitor layout, automatic fullscreen-game detection and a large downloadable wallpaper catalogue are not implemented yet.
- Do not run multiple wallpaper instances at once.

## License
MIT
