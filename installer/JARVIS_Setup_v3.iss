[Setup]
AppName=JARVIS File Manager
AppVersion=0.1.0-alpha
AppPublisher=JARVIS
SetupIconFile=..\assets\branding\jarvis.ico
DefaultDirName={autopf}\JARVIS File Manager
DefaultGroupName=JARVIS File Manager
OutputDir=..\..\dist_v3
OutputBaseFilename=JARVIS_Setup_v0.1.0-alpha
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\JARVIS.exe
DisableProgramGroupPage=yes

[Files]
Source: "..\..\dist_v3\JARVIS.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{group}\JARVIS File Manager"; Filename: "{app}\JARVIS.exe"
Name: "{autodesktop}\JARVIS File Manager"; Filename: "{app}\JARVIS.exe"

[Run]
Filename: "{app}\JARVIS.exe"; Description: "Launch JARVIS File Manager"; Flags: nowait postinstall skipifsilent
