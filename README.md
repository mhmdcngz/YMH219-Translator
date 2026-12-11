# YMH219-Translator

Windows Forms ile yazılmış **çok dilli bir çeviri uygulaması**. Kaynak ve hedef dil seçilir, metin yazılır ve çeviri [MyMemory](https://mymemory.translated.net/) web API'sinden alınıp ekranda gösterilir.

Fırat Üniversitesi, Nesne Tabanlı Programlama (YMH 219) dersi, ek uygulama ödevi (8. ödev).

## Özellikler

- **8 dil:** Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça ve Arapça arasında çeviri yapılır.
- **Dilleri değiştirme:** `⇄` butonu kaynak ve hedef dilin yerini değiştirir. Çeviri yapılmışsa metinlerin de yerini değiştirir.
- **Donmayan arayüz:** İstek asenkron gönderilir. Çeviri sürerken pencere kullanılabilir, **Çevir** butonu kapalı kalır ve durum yazısı "Çevriliyor..." olur.
- **Hata yönetimi:** Ağ, servis ve girdi hataları uygulamayı kapatmadan kullanıcıya bildirilir (ayrıntılar aşağıda).

## Kullanılan Teknolojiler

- **Dil:** C#
- **Platform:** .NET 10 (`net10.0-windows`)
- **Arayüz:** Windows Forms
- **Geliştirme ortamı:** Visual Studio 2026
- **Web API çağrısı:** `HttpClient`, `async` / `await`
- **JSON çözümleme:** `System.Text.Json`
- **NuGet paketleri:** Ek paket kullanılmadı. `HttpClient` ve `System.Text.Json` .NET ile birlikte gelir.

### Çeviri API'si

Uygulama [MyMemory API](https://mymemory.translated.net/doc/spec.php)'sini kullanır. API anahtarı ya da üyelik gerekmez, bu yüzden ayarlanması gereken bir anahtar yoktur.

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `AnaForm.cs` | Ana pencere: dil seçimi, girdi kontrolü, sonucun ve hata mesajlarının gösterilmesi. |
| `CeviriServisi.cs` | API'ye asenkron istek atar, cevabı çözer, teknik hataları anlaşılır mesajlara çevirir. |
| `CeviriYaniti.cs` | API'den gelen JSON cevabının C# karşılığı. |
| `CeviriHatasi.cs` | Çeviri yapılamadığında servisin fırlattığı özel hata sınıfı. |
| `Dil.cs` | Bir dilin kodu ve adı (ör. `tr`, Türkçe) ile desteklenen dillerin listesi. |

`CeviriServisi` formu tanımaz, form da HTTP ve JSON ayrıntılarını bilmez.

## Kurulum ve Çalıştırma

### Gereksinimler

- Windows 10/11
- [.NET 10 SDK](https://dotnet.microsoft.com/download) ya da .NET masaüstü geliştirme iş yükü kurulu Visual Studio 2026
- İnternet bağlantısı

### Visual Studio ile

1. Depoyu klonlayın:
   ```
   git clone https://github.com/mhmdcngz/YMH219-Translator.git
   ```
2. `YMH219-Translator.slnx` dosyasını Visual Studio ile açın.
3. **F5** ile çalıştırın.

### Komut satırıyla

```
cd YMH219-Translator
dotnet run
```

### Kullanım

1. Kaynak ve hedef dili seçin.
2. Sol kutuya metni yazın ve **Çevir**'e basın.
3. Çeviri sağ kutuda görünür, buradan kopyalanabilir.

## Ekran Görüntüleri

**Çeviri**

![Türkçeden İngilizceye çeviri](docs/ceviri.png)

**İnternet bağlantısı yokken**

![İnternet yokken gösterilen hata mesajı](docs/internet-yok.png)

## Hata Yönetimi

| Durum | Davranış |
|---|---|
| Boş metin | Uyarı penceresi, istek gönderilmez |
| Kaynak ve hedef dil aynı | Uyarı penceresi, istek gönderilmez |
| İnternet yok ya da servise ulaşılamıyor | "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." |
| Servis 15 saniye içinde cevap vermiyor | "Çeviri servisi zamanında cevap vermedi. Tekrar deneyin." |
| Servis HTTP hatası döndürüyor | Hata kodunu içeren hata penceresi |
| Servis metni çeviremiyor | "Çeviri servisi bu metni çeviremedi. Metni kısaltıp tekrar deneyin." |
| Cevap geçerli bir JSON değil | "Çeviri servisinden beklenmeyen bir cevap geldi." |

## Bilinen Sınırlamalar

- **İnternet gerekir:** Çevrimdışı çeviri yoktur.
- **Metin uzunluğu:** MyMemory tek istekte en fazla 500 karakter kabul eder, metin kutusu da bu sayıyla sınırlıdır. Uzun metinlerin çevirisi eksik gelebilir.
- **Günlük kota:** MyMemory'nin ücretsiz kullanımında günlük karakter sınırı vardır. Sınır dolunca çeviri yapılamaz.
- **Çeviri kalitesi:** MyMemory, kullanıcı katkılarını da içeren bir çeviri belleği kullanır. Bazı kısa ifadelerde hatalı sonuç dönebilir.
- **Dil algılama yok:** Kaynak dil elle seçilmelidir.
- **Geçmiş tutulmaz:** Yapılan çeviriler kaydedilmez.

## Geliştirici

- **Ad Soyad:** Muhammed Cengiz
- **Öğrenci Numarası:** 250541037
