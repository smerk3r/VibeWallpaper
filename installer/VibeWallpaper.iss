#define MyAppName "VibeWallpaper"
#define MyAppVersion "0.1.0"
#define MyAppExeName "VibeWallpaper.exe"
[Setup]
AppId={{6B7E7C4B-8E9A-4B0A-9C3D-12D4F5A6B701}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
DefaultDirName={autopf}\VibeWallpaper
DefaultGroupName={#MyAppName}
OutputDir=..\dist
OutputBaseFilename=VibeWallpaper_Setup
ArchitecturesInstallIn64BitMode=x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\{#MyAppExeName}
[Files]
Source: "..\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{autoprograms}\VibeWallpaper"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\VibeWallpaper"; Filename: "{app}\{#MyAppExeName}"
[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch VibeWallpaper"; Flags: postinstall nowait skipifsilent