#define MyAppName "Secret Agent Man"
#define MyAppVersion "1.0"
#define MyAppPublisher "Havet Software"
#define MyAppURL "https://secretagentman.80tal.se/"
#define MyAppExeName "SecretAgentMan.exe"

[Setup]
AppId={{F24FEF15-2160-4FA4-90EC-839C688F7EBB}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DisableProgramGroupPage=yes
OutputDir=D:\SecretAgentManSetup
OutputBaseFilename=InstallSecretAgentMan
SetupIconFile=D:\GitRepos\Secret-Agent-Man\SecretAgentMan\SecretAgentMan\secretagentman.ico
Compression=lzma
SolidCompression=yes
WizardStyle=modern

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "{#SourcePath}SecretAgentMan\SecretAgentMan\bin\Release\net48\*"; DestDir: "{app}"; Excludes: "*.pdb,cheat.dat"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent
