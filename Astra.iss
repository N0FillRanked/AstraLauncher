[Setup]
AppId=AstraLauncher.Desktop.x64
AppName=Astra Launcher
AppVersion=1.7.3.1
AppPublisher=Astra Launcher
VersionInfoVersion=1.7.3.1
DefaultDirName={localappdata}\Programs\Astra Launcher
DefaultGroupName=Astra Launcher
DisableProgramGroupPage=yes
DisableDirPage=no
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
WizardStyle=modern
SetupIconFile=FufuLauncher\Assets\WindowIcon.ico
UninstallDisplayIcon={app}\AstraLauncher.exe
MinVersion=10.0.19041
OutputDir=AstraRelease
OutputBaseFilename=AstraLauncher-1.7.3.1-win-x64-Setup
Compression=lzma2/fast
SolidCompression=yes
RestartApplications=no
AllowNoIcons=yes
[Languages]
Name: "zhcn"; MessagesFile: "FufuLauncher.Installer\ChineseSimplified.isl"
Name: "en"; MessagesFile: "compiler:Default.isl"
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
[Files]
Source: "Payload\*"; DestDir: "{app}"; Excludes: "config.ini"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "Payload\Plugins\FuFuPlugin\config.ini"; DestDir: "{app}\Plugins\FuFuPlugin"; Flags: onlyifdoesntexist
[Icons]
Name: "{group}\Astra Launcher"; Filename: "{app}\AstraLauncher.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\Astra Launcher"; Filename: "{app}\AstraLauncher.exe"; WorkingDir: "{app}"; Tasks: desktopicon
[Run]
Filename: "{app}\AstraLauncher.exe"; Description: "{cm:LaunchProgram,Astra Launcher}"; WorkingDir: "{app}"; Flags: nowait postinstall skipifsilent unchecked

