# POLAR - PLC İzleme ve Yönetim Uygulaması

[![CI](https://github.com/bytlhaydn/POLAR/actions/workflows/ci.yml/badge.svg)](https://github.com/bytlhaydn/POLAR/actions/workflows/ci.yml)

POLAR; Siemens S7 PLC'lere bağlanıp etiket (tag) izleme, alarm yönetimi,
trend/rapor oluşturma ve kullanıcı yetkilendirmesi sağlayan bir Windows
masaüstü uygulamasıdır.

**Dokümantasyon**: [Kullanım Kılavuzu](docs/OPERATOR_GUIDE.md) ·
[Mimari](docs/ARCHITECTURE.md) ·
[Sorun Giderme](docs/TROUBLESHOOTING.md) ·
[Geliştirici Kılavuzu](docs/DEVELOPMENT.md)

## Kurulum

1. [Releases](../../releases) sayfasından en güncel `POLAR-Setup-x.y.z.exe`
   dosyasını indirin.
2. Dosyayı çalıştırın. Windows "Yayıncısı bilinmiyor" uyarısı gösterebilir
   (uygulama henüz bir kod imzalama sertifikasıyla imzalanmadığı için) -
   **Diğer bilgiler > Yine de çalıştır** ile devam edin.
3. Kurulum sihirbazı yönetici onayı isteyecektir (UAC) - bu normaldir,
   çünkü uygulama tüm kullanıcıların ortak erişebileceği
   `C:\ProgramData\POLAR` klasörüne kurulur.
4. Sihirbazı tamamlayın. İsterseniz masaüstü kısayolu oluşturma seçeneğini
   işaretleyin.
5. Kurulum bitince POLAR otomatik açılabilir; açılmazsa Başlat menüsünden
   **POLAR** kısayolunu kullanın.

### Sistem gereksinimleri

- Windows 10/11, 64-bit
- Ekstra bir çalışma zamanı (runtime) kurmanıza gerek yok - kurulum paketi
  kendi .NET çalışma zamanını içerir (self-contained).
- TIA Portal proje senkronizasyon özelliklerini kullanacaksanız, o
  makinede Siemens TIA Portal Openness bileşenlerinin kurulu olması
  gerekir; kurulu değilse uygulamanın geri kalanı normal çalışmaya devam
  eder, sadece TIA senkronizasyon özelliği kullanılamaz.

## İlk çalıştırma

Uygulama ilk kez açıldığında henüz kayıtlı kullanıcı olmadığı için doğrudan
**Kayıt (Register)** ekranıyla karşılaşırsınız. İlk oluşturduğunuz hesap
otomatik olarak sistemdeki ilk kullanıcıdır - bu hesabı yönetici (Admin)
olarak kullanıp sonraki operatör/mühendis hesaplarını **Kullanıcı
Yönetimi** sayfasından siz oluşturabilirsiniz.

## Verilerin konumu

Veritabanı, günlükler, raporlar, yedekler ve anlık görüntüler kurulum
klasörünün altında tutulur:

```
C:\ProgramData\POLAR\
├── Data\        (veritabanı - kullanıcılar, tag'ler, alarm geçmişi, vb.)
├── Logs\        (uygulama günlükleri)
├── Reports\     (oluşturulan PDF/Excel/CSV raporları)
├── Backups\     (veritabanı yedekleri)
└── Snapshots\   (anlık görüntü kayıtları)
```

Bu klasör, kurulum sırasında standart (yönetici olmayan) kullanıcıların da
yazabilmesi için özel olarak izinlendirilmiştir - günlük kullanımda
uygulamayı yönetici olarak çalıştırmanıza gerek yoktur.

## Güncelleme

Yeni bir sürüm çıktığında aynı şekilde yeni `POLAR-Setup-x.y.z.exe`
dosyasını indirip çalıştırmanız yeterlidir; mevcut kurulumun üzerine
yüklenir ve `C:\ProgramData\POLAR` altındaki veriler (kullanıcılar, tag
geçmişi, alarm kayıtları) korunur.

## Kaldırma

Başlat menüsü > POLAR > **POLAR Kaldır**, ya da Windows **Ayarlar >
Uygulamalar** üzerinden kaldırabilirsiniz. Kaldırma işlemi
`C:\ProgramData\POLAR` altındaki veri klasörünü silmez (kayıtlı verileriniz
kalır); klasörü elle silmediğiniz sürece bir sonraki kurulumda veriler
olduğu gibi bulunur.

## Sorun giderme

Sık karşılaşılan sorunlar ve çözümleri için [docs/TROUBLESHOOTING.md](docs/TROUBLESHOOTING.md)'ye
bakın - "Address out of range" hatası, TIA senkron sorunları, kurulum
uyarıları gibi gerçek sahada karşılaşılmış vakalar kök nedenleriyle
birlikte anlatılıyor.

---

## Geliştiriciler için

Kod tabanının yapısı, derleme, çalıştırma ve CI/CD süreci için
[docs/DEVELOPMENT.md](docs/DEVELOPMENT.md)'ye bakın. Kısaca:

```powershell
# Kurulum paketini yeniden üretmek
installer/build-installer.ps1

# Yeni bir surum yayinlamak (release.yml otomatik paketi uretip yukler)
git tag v1.2.3
git push origin v1.2.3
```
