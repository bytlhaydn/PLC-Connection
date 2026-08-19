; POLAR kurulum paketi (Inno Setup).
;
; Uygulama, veritabani (Data\plc_monitor.db), gunlukler (Logs\), raporlar
; (Reports\), yedekler (Backups\) ve anlik goruntuleri (Snapshots\) kendi
; calisma klasorune gore (exe'nin bulundugu klasor) yazar - bkz.
; SQLiteConnectionFactory.vb, LoggingService.vb, Backup/Report Options
; siniflari. C:\Program Files altina kurulursa standart (yonetici olmayan)
; kullanicilar bu klasorlere yazamaz ve uygulama ilk calistirmada veritabani
; olusturamaz. Bu yuzden kurulum hedefi bilincli olarak
; {commonappdata}\POLAR (C:\ProgramData\POLAR) - makine geneli, tum
; kullanicilarin ortak eristigi, ve asagidaki [Dirs] blogunda acikca
; "users-modify" izniyle yazilabilir hale getirilen bir konum.
#define MyAppName "POLAR"
; release.yml passes /DMyAppVersion=x.y.z (from the pushed git tag) via
; ISCC's command line - #ifndef lets that override win, and this literal
; only applies when nobody set it first (a plain local
; build-installer.ps1 run with no -Version argument).
#ifndef MyAppVersion
  #define MyAppVersion "1.0.0"
#endif
#define MyAppPublisher "POLAR"
#define MyAppExeName "Plc_connection.exe"
#define MyPublishDir "..\publish\win-x64"

[Setup]
AppId={{990721AD-5870-496D-A6E3-A298F4F68DA1}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={commonappdata}\{#MyAppName}
DefaultGroupName={#MyAppName}
DisableProgramGroupPage=yes
DisableDirPage=yes
OutputDir=Output
OutputBaseFilename={#MyAppName}-Setup-{#MyAppVersion}
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
; ProgramData'ya makine geneli kurulum + izin ayari yapabilmek icin yonetici
; hakki gerekiyor; kurulumdan sonra normal (standart) kullanicilar uygulamayi
; yukseltme (elevation) olmadan calistirip veri yazabilir.
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
SetupIconFile=..\WinFormsApp1\Resources\AppIcon.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
ChangesEnvironment=no

[Languages]
Name: "turkish"; MessagesFile: "compiler:Languages\Turkish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "{#MyPublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

; {app} (ve NTFS mirasi yoluyla, uygulamanin sonradan olusturacagi Data\,
; Logs\, Reports\, Backups\, Snapshots\ alt klasorleri) standart kullanicilar
; icin de yazilabilir - aksi halde ilk calistirmada veritabani/gunluk
; olusturma yonetici yetkisi ister.
[Dirs]
Name: "{app}"; Permissions: users-modify

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{commondesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#MyAppName}}"; Flags: nowait postinstall skipifsilent
