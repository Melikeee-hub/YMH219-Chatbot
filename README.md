# YMH219 Chatbot

Yerel çalışan bir büyük dil modeliyle (LLM) sohbet etmeyi sağlayan Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi için geliştirilmiştir.

## Kullanılan Teknolojiler

- C# / .NET, Windows Forms
- Ollama (yerel LLM servisi), model: `gemma3:4b`
- HttpClient ve System.Text.Json (ek NuGet paketi gerekmez)

Yerel model kullanıldığı için API anahtarı gerekmez.

## Kurulum ve Çalıştırma

1. [Ollama](https://ollama.com) kurulur.
2. Terminalde model indirilir:

   ```
   ollama pull gemma3:4b
   ```

3. Depo klonlanır:

   ```
   git clone https://github.com/Melikeee-hub/YMH219-Chatbot.git
   ```

4. Çözüm dosyası Visual Studio ile açılır ve F5 ile çalıştırılır.

## Özellikler

- Mesaj gönderme ve botun yanıtını arayüzde görme
- Konuşma geçmişini tutarak bağlamı koruma
- Geçmişi temizleme
- Servise ulaşılamadığında anlaşılır hata mesajı gösterme

## Proje Yapısı

- `Mesaj.cs`: Tek bir sohbet mesajını temsil eder.
- `ChatServisi.cs`: Ollama'ya istek gönderir, konuşma geçmişini yönetir.
- `Form1.cs`: Kullanıcı arayüzü ve hata mesajları.

## Ekran Görüntüleri

### Sohbet
![Sohbet](images/sohbet.png)

### Bağlantı hatası
![Bağlantı hatası](images/hata.png)

## Bilinen Sınırlamalar

- Yanıt süresi bilgisayarın donanımına bağlıdır.
- Yanıt parça parça değil, tamamlanınca gösterilir.
- Konuşma geçmişi uygulama kapanınca silinir.
- Model adı kod içinde sabittir.

## Öğrenci

- Ad Soyad: Melike Keke
- Öğrenci No: 250541003
