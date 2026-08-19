# Sorun Giderme

Gerçek sahada karşılaşılmış, kök nedeni bulunmuş sorunlar. Her biri "belirti → neden → çözüm" şeklinde - amaç, aynı belirtiyi gördüğünüzde baştan hipotez üretmek yerine doğrudan buraya bakıp çözmeniz.

## Log dosyasını nasıl bulurum

- Kurulu (installer ile) sürüm: `C:\ProgramData\POLAR\Logs\`
- Geliştirme ortamı: `<proje>\bin\Debug\net10.0-windows\Logs\` (ya da `Release\...`)

Dosya adı gün bazlı (`2026-08-19.log` gibi). `[Error]` ve `[Warning]` satırlarını arayın.

---

## "Read Error: Received error from PLC: Address out of range."

**Belirti**: PLC Monitor'da bazı tag'ler (genelde aynı DB'nin belirli bir noktasından sonrasının tamamı) sürekli "-" gösteriyor, "Failed Reads" sayacı yüksek; tek tek "Read" ile denediğinizde de aynı hata çıkıyor.

**Neden**: Bu **bir bağlantı sorunu değil** - PLC isteği alıp bilerek reddediyor. İki olası kök neden:

1. **DB'nin (ya da içindeki bir Function Block instance'ının) "Optimized block access" ayarı açık.** Bir DB'nin kendi ayarı kapalı olsa bile, içine gömülü bir FB instance'ının **kendi** optimize erişim ayarı (TIA Portal'da o FB'nin Properties > Attributes) ayrı ayrı kapatılmalı. TIA Portal'ın DB editöründe **Offset sütunu boşsa**, bu neredeyse kesin işarettir.
2. Offline TIA projesi (tag listesinin geldiği yer) ile PLC'ye gerçekten indirilmiş program senkron değil - DB'ye sonradan eklenen üyeler henüz indirilmemiş.

**Çözüm**:
1. TIA Portal'da ilgili DB'yi ve içindeki her FB tipini (`Properties > Attributes`) kontrol edin, "Optimized block access" hepsinde kapalı olsun.
2. Compile edin ve DB editöründe **Offset sütununun gerçek sayılarla dolduğunu** doğrulayın (boşsa derleme sorunu var demektir).
3. PLC'ye tam download yapın.
4. POLAR'da TIA senkronizasyonunu yeniden çalıştırıp tag adreslerini tazeleyin (derlemeden önceki adresler artık geçersiz olabilir).

*Bu proje için gerçek bir sahada bu şekilde teşhis edilip çözüldü (DB310, `SIKICI_YONETIM_FB`).*

---

## PLC Monitor'da "Failed Reads" yüksek ama neden görünmüyor

**Neden**: `PLCMonitorPollingService`, her okuma turunda başarısız tag'lerin **gerçek** hata mesajını nedenine göre gruplayıp log dosyasına yazar - ama bunu sadece desen değiştiğinde yapar (her saniye aynı şeyi tekrar tekrar yazmamak için).

**Çözüm**: Log dosyasında `PLCMonitorPollingService` kaynaklı şu formatta bir satır arayın:
```
PLC Monitor polling: 354 tag(s) failed to read, grouped by reason:
  [340x] <hata metni> - e.g. TagAdi (DB310.DBX2448.4), ...
```
Bulamıyorsanız, tek bir tag'i sağdaki "Tag :" açılır kutusundan seçip elle "Read" deneyin - o zaman gerçek hata bir MessageBox olarak da çıkar.

---

## Kurulum sırasında "Yayıncısı bilinmiyor" uyarısı

**Neden**: Kurulum paketi henüz bir kod imzalama sertifikasıyla imzalanmadı.

**Çözüm**: **Diğer bilgiler > Yine de çalıştır** ile devam edin. Kalıcı çözüm için bkz. proje raporunun "En Yüksek Etkili 3 Adım" bölümü (kod imzalama).

---

## Uygulama ilk açılışta veritabanı/log oluşturamıyor

**Neden**: Uygulama veritabanı/log/rapor dosyalarını kendi çalışma klasörüne göre (`Application.StartupPath`) yazar. `C:\Program Files` gibi korumalı bir klasöre kurulduysa, standart (yönetici olmayan) kullanıcılar buraya yazamaz.

**Çözüm**: Resmi installer zaten bunu `C:\ProgramData\POLAR`'a, standart kullanıcı için de yazılabilir izinle kurarak çözüyor - bu hatayı görüyorsanız muhtemelen installer dışında bir yöntemle (elle kopyalanmış exe) çalıştırılıyordur; installer'ı kullanın.

---

## TIA senkronizasyonu çalışmıyor / "TiaOpennessHost.exe not found"

**Neden**: TIA Openness entegrasyonu, o makinede kurulu bir TIA Portal'ın `Siemens.Engineering.dll`'ine ihtiyaç duyar (bkz. [ARCHITECTURE.md](ARCHITECTURE.md)). TIA Portal kurulu değilse ya da `TiaOpennessHost\` alt klasörü eksikse bu özellik çalışmaz.

**Çözüm**: TIA Portal'ın o makinede kurulu olduğunu doğrulayın. Geliştirici iseniz, `TiaOpennessHost.vbproj`'un doğru derlendiğini (`dotnet build` çıktısında `TiaOpennessHost\TiaOpennessHost.exe` var mı) kontrol edin - CI bunu **kasıtlı olarak** atlar (`SkipTiaOpennessHost=true`), sadece gerçek bir TIA Portal kurulu makinede (self-hosted release runner'ı gibi) derlenir.

---

## PLC'ye bağlanamıyorum (genel)

1. Ayarlar > İletişim'den IP/rack/slot'u doğrulayın.
2. Aynı ağda olduğunuzdan ve S7 portunun (102/TCP) güvenlik duvarında engellenmediğinden emin olun.
3. PLC'yi ping'leyin - cevap yoksa sorun ağ/kablolama seviyesinde, uygulama tarafında değil.
4. Diagnostics sayfasındaki bağlantı geçmişine bakın - kopmalar tekrar mı ediyor, tek seferlik mi.
