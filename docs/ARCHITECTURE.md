# Mimari

Bu doküman POLAR'ın kod tabanına yeni giren bir geliştiricinin "bu neden böyle" sorularına cevap vermesi için yazıldı. Kullanım kılavuzu için [OPERATOR_GUIDE.md](OPERATOR_GUIDE.md)'ye, kurulum/geliştirme ortamı için [DEVELOPMENT.md](DEVELOPMENT.md)'ye bakın.

## Genel bakış

```mermaid
flowchart TB
    subgraph UI["WinForms UI (Form1 + 20+ sayfa)"]
        Login[LoginForm]
        Monitor[PLCMonitorControl]
        Tags[TagManagerControl]
        Alarms["Alarm Controls"]
        Reports[ReportsControl]
        Users[UserManagementControl]
    end

    subgraph Services["Services (147 sınıf)"]
        ReadEngine
        WriteEngine
        PLCService
        RetryPolicyService
        PLCRecoveryManager
        CommunicationWatchdogService
        AlarmRuleEvaluationService
        SessionService
        UserRepository
        PasswordHasher
        BackupService
        ReportServices["Csv/Excel/Pdf/Print ReportService"]
    end

    subgraph Data["Kalıcılık"]
        SQLite[(SQLite\nplc_monitor.db)]
    end

    subgraph PLCConn["PLC İletişimi"]
        S7netplus["S7netplus"]
        PLC[["Siemens S7 PLC"]]
    end

    subgraph TIA["TIA Openness Köprüsü (ayrı process)"]
        TIAProjectService
        Pipe[["Named Pipe IPC"]]
        Host["TiaOpennessHost.exe (net48)"]
        SiemensDLL["Siemens.Engineering.dll"]
        TIAPortal[["TIA Portal"]]
    end

    UI --> Services
    Services --> Data
    ReadEngine --> PLCService
    WriteEngine --> PLCService
    PLCService --> S7netplus --> PLC
    TIAProjectService --> Pipe --> Host --> SiemensDLL --> TIAPortal
    Tags -.->|tag import/senkron| TIAProjectService
```

## Katmanlar

### 1. Sunum katmanı — WinForms

`Form1` sol menüdeki 20'den fazla sayfayı (`PLCMonitorControl`, `TagManagerControl`, `WatchTableControl`, `AlarmControl` ailesi, `ReportsControl`, `UserManagementControl`, `SettingsControl`, ...) tek bir `pnlContent` alanında `LoadPage`/`Dock=Fill` ile değiştirerek gösterir - her sayfa kendi `UserControl`'ü, sekme/pencere değişimi yoktur.

- **Kimlik doğrulama**: `Form1_Load` → `AuthenticateUser()` → `LoginForm` (Login/Register/ChangePassword üç mod, tek form). "Oturumu açık tut" işaretlenirse `RememberedSessionService` bir sonraki açılışta `LoginForm`'u tamamen atlar.
- **Tema/görsel dil**: `ThemeService` (Light/Dark/System), `AppColors` (birleşik palet), `GradientBackground` + `ParticleBackground` (her sayfanın arka planı), `IconService` (prosedürel olarak çizilen vektör ikonlar, dosya asseti yok).
- **Yerelleştirme**: `LocalizationService`, her kontrolün `.Tag` alanına konan bir `StringKeys` sabiti üzerinden `Strings.resx`/`Strings.tr.resx`'ten otomatik çeviri uygular.

### 2. Servis katmanı

Her sayfa PLC/veritabanı ile doğrudan konuşmaz; aradaki servisler üzerinden gider. En kritik olanlar:

| Servis | Sorumluluk |
|---|---|
| `PLCService` | S7netplus üzerinden tek bir PLC bağlantısını sarmalar; tüm okuma/yazma buradan geçer (`SyncLock _plcLock`). |
| `ReadEngine` / `WriteEngine` | Adres/bağlantı/veri-tipi doğrulaması + tek deneme kısa retry + `ReadSucceeded`/`ReadFailed` olayları. Toplu okuma tek tek, sıralı yapılır (bkz. [TROUBLESHOOTING.md](TROUBLESHOOTING.md) - ölçek sınırlaması burada). |
| `RetryPolicyService`, `PLCRecoveryManager`, `CommunicationWatchdogService` | Bağlantı kopması/gecikme senaryolarında yeniden bağlanma ve sağlık izleme. |
| `PLCMonitorPollingService` | PLC Monitor sayfasının arkaplan canlı okuma döngüsü; başarısız okumaları nedenine göre gruplayıp loglar. |
| `TIAProjectService` | TIA Openness köprüsünün istemci tarafı (aşağıya bakın). |
| `SessionService`, `UserRepository`, `PasswordHasher` | Oturum durumu, kullanıcı CRUD, PBKDF2-SHA256 (100.000 iterasyon) parola hash'leme. |
| `BackupService` | Veritabanı/ayar dosyalarının yedeklenmesi. |
| `*ReportService` (Csv/Excel/Pdf/Print) | Rapor üretimi - `ReportsControl` bunları tek bir sayfada toplar. |

### 3. Veri katmanı

Tek bir SQLite dosyası (`Data\plc_monitor.db`, `SQLiteConnectionFactory` tarafından açılır, yoksa otomatik oluşturulur - WAL modu açık). `DatabaseInitializer` şemayı `CREATE TABLE IF NOT EXISTS` + gerektiğinde `AddColumnIfMissing` ile katmanlı/additive migration olarak yönetir; ayrı bir migration aracı yok.

### 4. PLC iletişimi

`PLCService`, S7netplus kütüphanesi üzerinden doğrudan bir S7 PLC'ye bağlanır. Adresler (`DB{n}.DBX/DBB/DBW/DBD{offset}`) ya elle Tag Manager'dan girilir ya da TIA Openness senkronizasyonundan otomatik üretilir (`S7AddressBuilder`).

### 5. TIA Openness köprüsü — ayrı bir process olmasının nedeni

`Siemens.Engineering.dll` (TIA Portal Openness API'si) .NET 10'da doğru çalışmıyor (`MissingMethodException`) ama .NET Framework 4.8'de sorunsuz. Bunu çözmek için:

- `TiaOpennessHost.vbproj` (net48, `Siemens.Engineering.dll`'e tek referans veren proje) ayrı bir `.exe` olarak derlenir ve ana uygulamanın çıktı klasörüne `TiaOpennessHost\` alt klasörü olarak kopyalanır (`Plc_connection.vbproj`'daki `CopyTiaOpennessHost*` target'ları).
- Ana uygulama (`TIAProjectService`) bu process'i gerektiğinde başlatır ve **Named Pipe** üzerinden JSON mesajlarıyla konuşur (`TiaOpenness.Contracts` projesindeki DTO'lar - `TiaIpcRequest`/`TiaIpcResponse`).
- `TiaOpenness.Contracts` iki tarafça da paylaşılan, Siemens'e bağımlı olmayan saf DTO/enum/adres-üretme kütüphanesidir (netstandard2.0), böylece her iki proje de aynı sözleşmeye göre konuşur.

Bu, "bir platform kısıtıyla karşılaşınca ne yapılır" sorusuna somut bir cevap - detaylar için ilgili `.vbproj` dosyalarındaki yorumlara bakın.

## Derleme ve dağıtım

- **CI** (`.github/workflows/ci.yml`): her push'ta GitHub'ın bulut runner'ında sadece ana uygulama derlenir (`-p:SkipTiaOpennessHost=true` - TIA Portal bulut runner'da yok).
- **Release** (`.github/workflows/release.yml`): bir `vX.Y.Z` tag'i push edildiğinde, TIA Portal + Inno Setup kurulu bir self-hosted runner'da `installer/build-installer.ps1` çalışır: self-contained `dotnet publish` + Inno Setup ile `Setup.exe` üretilir ve otomatik GitHub Release'e yüklenir.
- **Kurulum hedefi**: `C:\ProgramData\POLAR` (Program Files değil) - uygulama veritabanı/log/rapor gibi verileri kendi çalışma klasörüne göre yazdığı için, standart (yönetici olmayan) kullanıcıların da yazabilmesi gerekiyor; installer bunu `[Dirs] ... Permissions: users-modify` ile açıkça sağlıyor.

## Bilinen mimari sınırlamalar

Ayrıntılı değerlendirme için proje raporuna bakın; buradan sadece mimariyi doğrudan etkileyenler:

- `ReadEngine.ReadManyAsync` tag'leri **tek tek, sıralı** okur (S7.Net'in çoklu-öğe okuma desteği kullanılmıyor) - yüksek tag sayısında (bu kurulumda 1368+) gecikme tavanı oluşturur.
- Otomatik test yok; `ci.yml` sadece derleme hatalarını yakalar, davranış regresyonlarını değil.
