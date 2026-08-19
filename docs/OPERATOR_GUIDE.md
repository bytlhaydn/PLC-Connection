# Kullanım Kılavuzu

Bu kılavuz POLAR'ı sahada kullanacak operatör/mühendisler içindir. Kurulum için ana [README](../README.md)'ye, kod/mimari için [ARCHITECTURE.md](ARCHITECTURE.md)'ye bakın.

## İlk çalıştırma ve hesap oluşturma

Uygulama ilk açıldığında kayıtlı kullanıcı yoksa doğrudan **Kayıt Ol** ekranı gelir. Oluşturduğunuz ilk hesap otomatik olarak sistemin ilk kullanıcısıdır - bunu yönetici (Admin) gibi kullanıp sonraki hesapları **Kullanıcı Yönetimi** sayfasından siz oluşturursunuz.

Giriş ekranındaki **"Oturumu açık tut"** kutusunu işaretlerseniz, bir sonraki açılışta giriş ekranı hiç gösterilmez - doğrudan uygulamaya girersiniz. **Çıkış Yap** yaptığınızda bu otomatik olarak unutulur, tekrar giriş sorulur.

## Roller

| Rol | Yetki |
|---|---|
| **Operator** | Sadece izleme - tag/alarm değerlerini görebilir, yazamaz. |
| **Engineer** | Operator + PLC'ye yazma/zorlama (force), Tag/Alarm Kuralı düzenleme. |
| **Admin** | Engineer + Kullanıcı Yönetimi ve hassas Ayarlar bölümleri. |

Yetkisiz bir işlem denendiğinde "Erişim Reddedildi" mesajı gösterilir - hatayı gizlemez, sadece engeller.

## Sol menü - sayfa sayfa

### Dashboard
Genel durum özeti - bağlı PLC sayısı, okuma başarı oranı, aktif alarm sayısı gibi KPI kartları.

### PLC Manager → Connect
Önce burada bir PLC tanımlayın (IP adresi, rack, slot, CPU tipi) ve **Connect**'e basın. Diğer tüm sayfalar (PLC Monitor, Watch Table, Trend, ...) bu bağlantıyı paylaşır.

### PLC Monitor
Seçili PLC'nin tüm tag'lerini canlı (Live Polling, varsayılan 1 sn) gösterir. Sağdaki **Write Value** panelinden tek bir tag seçip okuyabilir/yazabilirsiniz. Durum çubuğunda **Failed Reads** sayısı görürseniz, aynı satırda **Tags Read**/**Poll Duration** ile birlikte log dosyasına bakın (bkz. [TROUBLESHOOTING.md](TROUBLESHOOTING.md)).

### Tag Manager
Tag'leri elle ekleyip düzenleyebilir, ya da TIA Portal'dan Openness senkronizasyonuyla otomatik içe aktarabilirsiniz (TIA Portal'ın o makinede kurulu olması gerekir).

### Watch Table
Tag Manager'daki tag'lerden kendi izleme listelerinizi (Watch List) oluşturup canlı takip edebileceğiniz, daha odaklı bir görünüm.

### Diagnostics
Bağlantı sağlığı, okuma/yazma istatistikleri, sistem performans göstergeleri - "PLC ile aramda bir sorun mu var" sorusunun ilk bakılacağı yer.

### Alarms (alt menü)
- **Alarm Rules**: hangi tag hangi koşulda (>, <, ==, ...) alarm üretir, burada tanımlanır.
- **Alarm History / Timeline / Statistics / Reports**: geçmiş alarmların listesi, zaman çizelgesi, istatistik ve rapor görünümleri.

### Trend
Seçili tag'lerin zaman içindeki değerlerini grafik olarak gösterir.

### Snapshots
Belirli bir andaki tüm tag değerlerinin "fotoğrafını" kaydedip sonra karşılaştırabilirsiniz.

### Write History
PLC'ye yapılan her yazma işleminin kaydı - kim, ne zaman, hangi tag'e, hangi değeri yazdı.

### Log Viewer
Uygulamanın kendi log dosyasını (aynı `Logs\` klasörü) arayüz içinden arayıp filtreleyebileceğiniz sayfa.

### Reports
Sistem sağlığı, iletişim, PLC bilgisi gibi raporları PDF/Excel/CSV olarak üretir.

### User Management *(sadece Admin)*
Kullanıcı ekleme/düzenleme/devre dışı bırakma, rol atama, parola sıfırlama.

### Settings
İletişim (poll aralığı, zaman aşımı), genel ayarlar, tema, dil, veritabanı/yedekleme ayarları.

### Email Notifications *(sadece Admin)*
SMTP ayarları + hangi alarm seviyesinden itibaren e-posta gönderileceği. **Test E-postası Gönder** ile doğrulayabilirsiniz.

## Sık yapılan işlemler

**Yeni bir tag eklemek**: Tag Manager → Add → Name/Address/DataType girin, ya da TIA senkronizasyonunu çalıştırın.

**Bir tag'e yazmak**: PLC Monitor → sağdaki "Tag :" açılır kutusundan tag'i seçin (⚠️ "-- Read All Tags --" seçili bırakmayın, tekil okuma/yazma yapmaz) → New Value girin → Write.

**Alarm kuralı eklemek**: Alarms → Alarm Rules → Add → tag, koşul ve eşik değeri belirleyin.

**Veritabanını yedeklemek**: Settings → Backup, ya da BackupService'in ürettiği otomatik yedekleri kontrol edin.
