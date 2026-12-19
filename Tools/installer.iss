; Inno Setup 6 script: packs the Windows build into Builds\Installer\CampusLockdown-Setup.exe.
;   pwsh Tools/agent.ps1 player core        (build the game first)
;   ISCC.exe Tools\installer.iss
#define Name "Campus Lockdown"
#define Exe "CampusLockdown.exe"

[Setup]
AppId={{6F1B7A52-3C1E-4C8B-9D5A-2E7B0C4A91D3}
AppName={#Name}
AppVersion=1.0
; installs for the current user, so no administrator rights are asked for
PrivilegesRequired=lowest
DefaultDirName={autopf}\{#Name}
DisableProgramGroupPage=yes
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\Builds\Installer
OutputBaseFilename=CampusLockdown-Setup
UninstallDisplayIcon={app}\{#Exe}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern

[Tasks]
Name: desktopicon; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "..\Builds\Windows\*"; DestDir: "{app}"; Flags: recursesubdirs createallsubdirs ignoreversion; Excludes: "*_BackUpThisFolder_ButDontShipItWithYourGame"

[Icons]
Name: "{autoprograms}\{#Name}"; Filename: "{app}\{#Exe}"
Name: "{autodesktop}\{#Name}"; Filename: "{app}\{#Exe}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#Exe}"; Description: "{cm:LaunchProgram,{#Name}}"; Flags: nowait postinstall skipifsilent
