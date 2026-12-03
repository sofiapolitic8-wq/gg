#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif

#define MyAppName "XLV"
#define MyAppPublisher "Roshan.io"
#define MyAppExeName "XLV.exe"

[Setup]
AppId={{B7A2D4D1-6C4A-4C8F-9B42-6C7A2026A001}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={localappdata}\Programs\XLV
DefaultGroupName=XLV
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64
ArchitecturesInstallIn64BitMode=x64
OutputDir=..\artifacts
OutputBaseFilename=XLV-Setup-{#MyAppVersion}-x64
SetupIconFile=..\src\XLV\Assets\xlv.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName=XLV
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
CloseApplications=yes
RestartApplications=no

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional icons:"; Flags: unchecked

[Files]
Source: "..\artifacts\publish\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\XLV"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\XLV"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch XLV"; Flags: nowait postinstall skipifsilent
