# POLAR - PLC İzleme ve Yönetim Uygulaması

POLAR; Siemens S7 PLC'lere bağlanıp etiket (tag) izleme, alarm yönetimi,
trend/rapor oluşturma ve kullanıcı yetkilendirmesi sağlayan bir Windows
masaüstü uygulamasıdır.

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

- **PLC'ye bağlanamıyorum**: Ayarlar > İletişim sayfasından IP adresi,
  rack/slot ve bağlantı türü ayarlarını kontrol edin; ayrıca PLC ile aynı
  ağda olduğunuzdan ve güvenlik duvarının S7 iletişim portunu (102/TCP)
  engellemediğinden emin olun.
- **TIA senkronizasyon özelliği çalışmıyor**: Bu özellik, o bilgisayarda
  kurulu bir TIA Portal Openness bileşeni gerektirir; kurulu değilse
  özelliğin geri kalanı etkilenmeden devre dışı kalır.
- **E-posta bildirimleri gitmiyor**: Ayarlar > E-posta Bildirimleri
  sayfasından SMTP bilgilerini girip **Test E-postası Gönder** ile
  doğrulayın.

---

## Geliştiriciler için: kurulum paketini yeniden üretmek

```powershell
cd installer
./build-installer.ps1
```

Bu script sırasıyla: önceki publish çıktısını temizler, ana projeyi
self-contained win-x64 Release olarak `publish\win-x64` altına yayımlar
(TIA Openness Host bileşeni dahil) ve Inno Setup ile `installer\Output\`
altına `POLAR-Setup-x.y.z.exe` üretir.

Önkoşul: [Inno Setup 6](https://jrsoftware.org/isdl.php) kurulu olmalı
(ücretsiz). Sürüm numarasını değiştirmek için `installer/Setup.iss`
içindeki `MyAppVersion` tanımını güncelleyin.
