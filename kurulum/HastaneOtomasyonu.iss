; Hastane Otomasyonu kurulum betiği (Inno Setup 6)
; Setup dosyasını üretmek için: kurulum\setup-olustur.ps1

#define Ad "Hastane Otomasyonu"
#define Surum "1.2.0"
#define Program "HospitalAutomation.UI.exe"

[Setup]
AppId={{7B0C2B52-6E0B-4B0E-9C7E-2D5B1C6A9F41}
AppName={#Ad}
AppVersion={#Surum}
AppVerName={#Ad} {#Surum}
DefaultDirName={autopf}\HastaneOtomasyonu
DisableWelcomePage=no
DisableDirPage=no
DisableProgramGroupPage=yes
; Yalnızca kurulumu yapan kullanıcıya kurulur, yönetici izni gerekmez
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
WizardStyle=modern
SetupIconFile=..\HospitalAutomation.UI\Assets\hospital.ico
UninstallDisplayIcon={app}\{#Program}
OutputDir=..\teslim
OutputBaseFilename=HastaneOtomasyonu-Setup
Compression=lzma2/max
SolidCompression=yes

[Languages]
Name: "turkce"; MessagesFile: "compiler:Languages\Turkish.isl"

[Tasks]
Name: "masaustu"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
; Kişisel ayarlar (appsettings.json) hiçbir zaman setup dosyasına girmez
Source: "..\artifacts\yayin\*"; DestDir: "{app}"; Excludes: "appsettings*.json,*.pdb"; Flags: ignoreversion recursesubdirs
Source: "..\HospitalAutomation.UI\appsettings.example.json"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\{#Ad}"; Filename: "{app}\{#Program}"
Name: "{autodesktop}\{#Ad}"; Filename: "{app}\{#Program}"; Tasks: masaustu

[Run]
Filename: "{app}\{#Program}"; Description: "{cm:LaunchProgram,{#Ad}}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
; Kurulum sırasında oluşturulan ayar dosyası
Type: files; Name: "{app}\appsettings.json"

[Code]
const
  DotNetSayfasi = 'https://dotnet.microsoft.com/download/dotnet/8.0';

var
  AyarSayfasi: TInputQueryWizardPage;

{ .NET Masaüstü Çalışma Zamanı 8 veya daha yenisi kurulu mu? }
function DotNetKurulu: Boolean;
var
  Klasor: TFindRec;
begin
  Result := False;
  if FindFirst(ExpandConstant('{commonpf64}\dotnet\shared\Microsoft.WindowsDesktop.App\*'), Klasor) then
  try
    repeat
      if StrToIntDef(Copy(Klasor.Name, 1, Pos('.', Klasor.Name) - 1), 0) >= 8 then
        Result := True;
    until not FindNext(Klasor);
  finally
    FindClose(Klasor);
  end;
end;

function LocalDbKurulu: Boolean;
var
  Surumler: TArrayOfString;
begin
  Result := RegGetSubkeyNames(HKLM64, 'SOFTWARE\Microsoft\Microsoft SQL Server Local DB\Installed Versions', Surumler)
    and (GetArrayLength(Surumler) > 0);
end;

function InitializeSetup: Boolean;
var
  Hata: Integer;
begin
  Result := True;
  if not DotNetKurulu then
    if SuppressibleMsgBox('Programın çalışması için .NET 8 Masaüstü Çalışma Zamanı (veya daha yenisi) gerekiyor, ' +
        'ancak bu bilgisayarda bulunamadı.' + #13#10#13#10 +
        'İndirme sayfası açılsın mı? Kurduktan sonra bu kurulumu yeniden başlatınız.',
        mbConfirmation, MB_YESNO, IDNO) = IDYES then
    begin
      ShellExec('open', DotNetSayfasi, '', '', SW_SHOWNORMAL, ewNoWait, Hata);
      Result := False;
    end;
end;

procedure InitializeWizard;
var
  Aciklama: String;
begin
  Aciklama := 'Veritabanı ilk açılışta örnek kayıtlarla kendiliğinden oluşturulur. API anahtarı olmadan ' +
    'yapay zekâ dışındaki her şey çalışır.';
  if not LocalDbKurulu then
    Aciklama := 'Bu bilgisayarda SQL Server LocalDB bulunamadı. LocalDB''yi kurunuz veya kullanacağınız ' +
      'SQL Server''ın adını yazınız.';

  AyarSayfasi := CreateInputQueryPage(wpSelectTasks, 'Bağlantı Ayarları',
    'Programın kullanacağı veritabanını ve yapay zekâ anahtarını giriniz.', Aciklama);
  AyarSayfasi.Add('SQL Server adı:', False);
  AyarSayfasi.Add('Veritabanı adı:', False);
  AyarSayfasi.Add('Google Gemini API anahtarı (isteğe bağlı):', True);

  AyarSayfasi.Values[0] := ExpandConstant('{param:SUNUCU|(localdb)\MSSQLLocalDB}');
  AyarSayfasi.Values[1] := ExpandConstant('{param:VERITABANI|HospitalAutomationDb}');
end;

function AyarDosyasi: String;
begin
  Result := AddBackslash(WizardDirValue) + 'appsettings.json';
end;

{ Yeniden kurulumda var olan ayarlar korunur. }
function ShouldSkipPage(PageID: Integer): Boolean;
begin
  Result := (PageID = AyarSayfasi.ID) and FileExists(AyarDosyasi);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := (CurPageID <> AyarSayfasi.ID)
    or ((Trim(AyarSayfasi.Values[0]) <> '') and (Trim(AyarSayfasi.Values[1]) <> ''));
  if not Result then
    MsgBox('SQL Server adını ve veritabanı adını giriniz.', mbError, MB_OK);
end;

{ JSON metninde ters eğik çizgi ve çift tırnak kaçış karakteriyle yazılır. }
function JsonMetni(Deger: String): String;
begin
  Result := Trim(Deger);
  StringChangeEx(Result, '\', '\\', True);
  StringChangeEx(Result, '"', '\"', True);
end;

{ Şablondaki yer tutucuları doldurup appsettings.json dosyasını oluşturur. }
procedure AyarlariYaz;
var
  Satirlar: TArrayOfString;
  I: Integer;
begin
  if not LoadStringsFromFile(ExpandConstant('{app}\appsettings.example.json'), Satirlar) then
    RaiseException('Ayar şablonu okunamadı.');

  for I := 0 to GetArrayLength(Satirlar) - 1 do
  begin
    StringChangeEx(Satirlar[I], 'SUNUCU_ADI', JsonMetni(AyarSayfasi.Values[0]), True);
    StringChangeEx(Satirlar[I], 'VERITABANI_ADI', JsonMetni(AyarSayfasi.Values[1]), True);
    StringChangeEx(Satirlar[I], 'GEMINI_API_ANAHTARINIZ', JsonMetni(AyarSayfasi.Values[2]), True);
  end;

  if not SaveStringsToUTF8FileWithoutBOM(AyarDosyasi, Satirlar, False) then
    RaiseException('Ayar dosyası yazılamadı.');
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if (CurStep = ssPostInstall) and not FileExists(AyarDosyasi) then
    AyarlariYaz;
end;
