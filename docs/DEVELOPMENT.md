# Geliştirici Kılavuzu

Kod tabanına katkı yapacaklar için. Mimari genel bakış için [ARCHITECTURE.md](ARCHITECTURE.md)'ye bakın.

## Gereksinimler

- Windows 10/11
- .NET 10 SDK
- Visual Studio 2022+ (WinForms Designer için) ya da herhangi bir editör + `dotnet` CLI
- *(Opsiyonel, sadece TIA Openness senkronizasyonunu geliştirecekseniz)* TIA Portal V18 - `TiaOpennessHost.vbproj`'un `Siemens.Engineering.dll`'e olan `HintPath` referansı bunu gerektirir. Kurulu değilse ana uygulama yine sorunsuz derlenir/çalışır, sadece TIA senkron özelliği devre dışı kalır.

## Proje yapısı

```
WinFormsApp1/           Ana uygulama (net10.0-windows, WinForms)
TiaOpenness.Contracts/  Siemens'e bağımlı olmayan paylaşılan DTO/adres-üretme (netstandard2.0)
TiaOpennessHost/        TIA Openness IPC host (net48 - Siemens.Engineering.dll'e ihtiyaç duyar)
installer/              Inno Setup script + build-installer.ps1
docs/                   Bu klasör
.github/workflows/      CI/CD
```

## Derleme

```powershell
# Sadece ana uygulama (TiaOpennessHost dahil, TIA Portal kuruluysa)
dotnet build WinFormsApp1/Plc_connection.vbproj -c Debug

# TIA Portal kurulu değilse (CI'nin yaptığı gibi)
dotnet build WinFormsApp1/Plc_connection.vbproj -c Debug -p:SkipTiaOpennessHost=true
```

`SkipTiaOpennessHost=true`, `TiaOpennessHost.vbproj`'un `ProjectReference`'ını ve onu ana uygulamanın çıktı klasörüne kopyalayan iki `Target`'ı (`CopyTiaOpennessHost`/`CopyTiaOpennessHostToPublishDir`) devre dışı bırakır - `Plc_connection.vbproj`'daki `Condition`'lara bakın.

## Çalıştırma

```powershell
dotnet run --project WinFormsApp1/Plc_connection.vbproj
```

İlk açılışta kayıtlı kullanıcı yoksa doğrudan Kayıt Ol ekranı gelir (bkz. [OPERATOR_GUIDE.md](OPERATOR_GUIDE.md)).

## Kurulum paketi üretmek

```powershell
installer/build-installer.ps1
# ya da belirli bir surum numarasiyla:
installer/build-installer.ps1 -Version "1.2.3"
```

Önkoşul: [Inno Setup 6](https://jrsoftware.org/isdl.php). Script self-contained bir `dotnet publish` yapar, ardından Inno Setup ile `installer\Output\POLAR-Setup-*.exe` üretir.

## Testler

```powershell
dotnet test Tests/Plc_connection.Tests.vbproj
```

`Tests/` projesi PasswordHasher, S7AddressBuilder (Siemens tip → flat adres eşlemesi) ve PLCService'in `Friend` yapılmış adres-parse yardımcılarını (`TryParseBitAddress`/`TryParseFixedWidthAddress`/`TryParseDoubleWordAddress`) kapsıyor - hepsi canlı bir PLC bağlantısı ya da veritabanı gerektirmeyen, saf mantık parçaları. `PLCService`'e yeni bir `Friend` üye eklerseniz `Plc_connection.vbproj`'daki `InternalsVisibleTo` sayesinde test projesinden erişilebilir.

**Henüz test edilmeyenler**: `ReadEngine`/`WriteEngine`'in gerçek PLC I/O'ya giden kısmı (canlı bağlantı ya da bir sahte/mock `PLCService` gerektirir - `PLCService` şu an bir arayüz (interface) arkasında değil), UI katmanı.

## CI/CD

- **`.github/workflows/ci.yml`** — her push/PR'da GitHub'ın ücretsiz bulut runner'ında ana uygulamayı derler ve `Tests/` projesini çalıştırır (`-p:SkipTiaOpennessHost=true`).
- **`.github/workflows/release.yml`** — `v*.*.*` deseninde bir tag push edildiğinde, **self-hosted** bir runner'da (TIA Portal + Inno Setup kurulu, bkz. Settings > Actions > Runners) kurulum paketini üretip GitHub Release'e yükler. `pull_request` ile asla tetiklenmez - repo public olduğu için bu bilinçli bir güvenlik kararı (aksi halde bir fork'tan gelen PR bu makinede kod çalıştırabilirdi).

**Yeni bir sürüm çıkarmak:**
```bash
git tag v1.2.3
git push origin v1.2.3
```

## Kod kuralları / yerleşik desenler

Yeni kod yazarken kod tabanında zaten kurulmuş şu desenlere uyun (dosyaların başındaki yorumlar genelde *neden* böyle yapıldığını açıklar, sadece *ne* yaptığını değil - önce onları okuyun):

- **Servisler**, PLC/veritabanı bağlantısını kendi başına açmaz; `PLCService`/`SQLiteConnectionFactory` üzerinden gider.
- **Okuma/yazma** her zaman `ReadEngine`/`WriteEngine` üzerinden - doğrulama, retry ve olaylar (`ReadSucceeded`/`ReadFailed`) tek yerde.
- **Yeni bir sayfa eklerken**: `GradientBackground.Apply(...)` ve varsa `IconService` ile ikon eklemeyi unutmayın - tüm sayfalarda tutarlı görünüm için kurulmuş bir konvansiyon.
- **WinForms z-order**: aynı konuma yerleştirilen kontrollerde sonradan `.Controls.Add()` edilen üstte kalır - `Dock=Fill` bir grid eklerken, üstüne binebilecek başka kontrolleri (başlık/buton) önceden gizleyin ya da farklı bir konteynıra taşıyın (bkz. `PLCMonitorControl`'deki `lblReadHeader`/`btnRead` düzeltmesi, bir git commit'inde örneklenmiş).
- **Yerelleştirme**: yeni bir metin eklerken `StringKeys.vb`'ye bir sabit + `Strings.resx`/`Strings.tr.resx`'e karşılığını ekleyin, kontrolün `.Tag`'ini o anahtara ayarlayın.

## Bilinen eksikler (katkı fırsatları)

- Test kapsamı sadece saf mantık katmanında - `ReadEngine`'in retry/fail-fast kararı gibi PLC I/O'ya dokunan mantık henüz test edilmiyor (`PLCService`'i bir arayüz arkasına almak gerekir).
- `ReadEngine.ReadManyAsync` tag'leri sıralı okuyor - S7.Net'in çoklu-öğe okuma desteğiyle batch'lenebilir.
- Kurulum paketi kod imzalı değil (bilinçli olarak ertelendi - bkz. proje raporu).
