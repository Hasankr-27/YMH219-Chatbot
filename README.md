# YMH219-Chatbot

**Hasan Kara – 250541015**
YMH 219 Nesne Tabanlı Programlama – Ek Uygulama Ödevi 9: Chatbot with LLMs

Büyük dil modelleriyle (LLM) sohbet edilebilen bir Windows Forms masaüstü uygulaması. Uygulama, Groq'un OpenAI uyumlu API'si üzerinden modele mesaj gönderir, konuşma geçmişini tutarak botun önceki mesajları hatırlamasını sağlar.

## Ekran Görüntüleri

| Sohbet ekranı | Rol seçimi (İngilizce öğretmeni) |
|---|---|
| <img width="717" height="631" alt="ekran-sohbet" src="https://github.com/user-attachments/assets/99d6a3bb-4b7f-470b-9055-972e661bf95a" /> | <img width="716" height="635" alt="ekran-rol" src="https://github.com/user-attachments/assets/5f45f508-a2e1-4c76-b126-6841e9bd677c" /> |

## Özellikler

- LLM ile mesajlaşma (Enter ile gönderme, Shift + Enter ile yeni satır)
- Konuşma geçmişi: bot önceki mesajları hatırlar, modele son 20 mesaj gönderilir
- Model seçimi: `openai/gpt-oss-120b`, `openai/gpt-oss-20b`, `llama-3.1-8b-instant`
- Rol seçimi: Genel asistan, Ders asistanı, İngilizce öğretmeni, Kod yardımcısı (sistem talimatı olarak gönderilir, geçmişe yazılmaz)
- Sohbeti kaydetme ve yükleme: konuşma `%APPDATA%\YMH219-Chatbot\gecmis.json` dosyasına kaydedilir, program yeniden açılınca geri yüklenir
- Sohbeti temizleme
- Asenkron istek: bot cevap yazarken pencere donmaz
- Hata yönetimi: geçersiz API anahtarı, istek limiti, bağlantı hatası, zaman aşımı ve hatalı model adı için anlaşılır Türkçe mesajlar; gönderilemeyen mesaj kutuda geri kalır
- Bozuk geçmiş dosyası silinmez, `gecmis.bozuk_tarih.json` olarak yedeklenir

## Kullanılan Teknolojiler

- C# / .NET 8 / Windows Forms
- Groq API (OpenAI uyumlu `chat/completions` uç noktası)
- `HttpClient` ve `async` / `await`
- `System.Text.Json` (istek gövdesi, cevap çözme, geçmiş dosyası)

## Proje Yapısı

| Dosya | Görevi |
|---|---|
| `ChatMesaji.cs` | Tek bir mesajı temsil eder (rol ve içerik) |
| `ChatServisi.cs` | API'ye istek gönderir, konuşma geçmişini ve sistem talimatını yönetir |
| `ChatException.cs` | Sohbet hataları için özel istisna sınıfı |
| `ApiAnahtari.cs` | API anahtarını ortam değişkeninden veya `apikey.txt` dosyasından okur |
| `GecmisDeposu.cs` | Konuşma geçmişini JSON dosyasına kaydeder ve yükler |
| `Form1.cs` | Arayüz: model ve rol seçimi, sohbet alanı, mesaj kutusu, durum çubuğu |

## Kurulum ve Çalıştırma

1. Repoyu klonlayın ve `YMH219-Chatbot.slnx` dosyasını Visual Studio ile açın.
2. https://console.groq.com adresinden ücretsiz bir API anahtarı alın.
3. Anahtarı iki yoldan biriyle tanımlayın:
   - Proje klasöründe (`.csproj` dosyasının yanında) `apikey.txt` adında bir dosya oluşturup içine yalnızca anahtarı yazın, **veya**
   - `GROQ_API_KEY` adında bir ortam değişkeni tanımlayın.
4. Projeyi derleyip çalıştırın (F5).

## Güvenlik Notu

API anahtarı kaynak kodda yer almaz ve repoya yüklenmemiştir. `apikey.txt` dosyası `.gitignore` içine eklenmiştir.

## Bilinen Sınırlamalar

- Uygulama çalışmak için internet bağlantısı ve geçerli bir Groq API anahtarı gerektirir.
- Ücretsiz Groq hesabında istek limiti vardır; limit aşılınca bir süre beklemek gerekir.
- Model listesi sabittir; Groq bir modeli kaldırırsa o model hata verir.
- Modelin cevaplarındaki Markdown işaretleri (`**`, `###` gibi) biçimlendirilmeden düz metin olarak görünür.
- Bot gerçek zamanlı bilgiye (hava durumu, güncel haberler) erişemez.
