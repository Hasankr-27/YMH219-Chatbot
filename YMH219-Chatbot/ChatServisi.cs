using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    // Groq (OpenAI uyumlu) API ile sohbet eden ve konuşma geçmişini tutan servis
    public class ChatServisi
    {
        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri("https://api.groq.com/openai/v1/"),
            Timeout = TimeSpan.FromSeconds(60)
        };

        private const int MaksimumGecmis = 20;   // modele en fazla son 20 mesaj gönderilir

        private readonly string apiAnahtari;
        private readonly List<ChatMesaji> gecmis = new List<ChatMesaji>();

        public string Model { get; set; } = "openai/gpt-oss-120b";
        // Seçilen rolün talimatı. Her istekte başa eklenir ama geçmişe kaydedilmez.
        public string SistemTalimati { get; set; } = "";
        public IReadOnlyList<ChatMesaji> Gecmis => gecmis;

        public ChatServisi(string apiAnahtari)
        {
            this.apiAnahtari = apiAnahtari;
        }

        public async Task<string> GonderAsync(string mesaj)
        {
            if (string.IsNullOrWhiteSpace(mesaj))
                throw new ArgumentException("Boş mesaj gönderilemez.");

            var kullaniciMesaji = new ChatMesaji("user", mesaj.Trim());
            gecmis.Add(kullaniciMesaji);

            try
            {
                string cevap = await IstekGonderAsync();
                gecmis.Add(new ChatMesaji("assistant", cevap));
                return cevap;
            }
            catch
            {
                gecmis.Remove(kullaniciMesaji);   // başarısız mesaj geçmişte kalmasın
                throw;
            }
        }

        public void Temizle() => gecmis.Clear();
        // Kaydedilmiş geçmişi servise geri yükler
        public void Yukle(IEnumerable<ChatMesaji> mesajlar)
        {
            gecmis.Clear();
            gecmis.AddRange(mesajlar);
        }

        private async Task<string> IstekGonderAsync()
        {
            // Sistem talimatı varsa en başa eklenir (geçmişe yazılmaz)
            var mesajlar = new List<ChatMesaji>();
            if (!string.IsNullOrWhiteSpace(SistemTalimati))
                mesajlar.Add(new ChatMesaji("system", SistemTalimati));
            mesajlar.AddRange(gecmis.TakeLast(MaksimumGecmis));

            var govde = new
            {
                model = Model,
                messages = mesajlar
            };
            string json = JsonSerializer.Serialize(govde);

            using var istek = new HttpRequestMessage(HttpMethod.Post, "chat/completions")
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json")
            };
            istek.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiAnahtari);

            HttpResponseMessage cevap;
            try
            {
                cevap = await http.SendAsync(istek);
            }
            catch (HttpRequestException ex)
            {
                throw new ChatException("Sohbet servisine bağlanılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }
            catch (TaskCanceledException ex)
            {
                throw new ChatException("Sohbet servisi zamanında yanıt vermedi (zaman aşımı).", ex);
            }

            using (cevap)
            {
                string icerik = await cevap.Content.ReadAsStringAsync();

                if (!cevap.IsSuccessStatusCode)
                    throw new ChatException(HataMesaji(cevap.StatusCode, icerik));

                return CevabiCoz(icerik);
            }
        }

        // choices[0].message.content alanını çıkarır
        private static string CevabiCoz(string json)
        {
            try
            {
                using JsonDocument belge = JsonDocument.Parse(json);
                string? metin = belge.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                if (string.IsNullOrWhiteSpace(metin))
                    throw new ChatException("Model boş bir cevap döndürdü.");

                return metin.Trim();
            }
            catch (Exception ex) when (ex is JsonException || ex is KeyNotFoundException || ex is IndexOutOfRangeException)
            {
                throw new ChatException("Servisten gelen cevap okunamadı.", ex);
            }
        }

        private static string HataMesaji(HttpStatusCode kod, string icerik)
        {
            // Servisin kendi hata açıklamasını almaya çalış
            string detay = "";
            try
            {
                using JsonDocument belge = JsonDocument.Parse(icerik);
                detay = belge.RootElement.GetProperty("error").GetProperty("message").GetString() ?? "";
            }
            catch { /* açıklama okunamazsa boş kalsın */ }

            return kod switch
            {
                HttpStatusCode.Unauthorized => "API anahtarı geçersiz. apikey.txt dosyasını kontrol edin.",
                HttpStatusCode.TooManyRequests => "İstek limiti aşıldı. Biraz bekleyip tekrar deneyin.",
                HttpStatusCode.NotFound or HttpStatusCode.BadRequest =>
                    "İstek reddedildi (model adı hatalı olabilir).\n" + detay,
                _ => $"Servis hata döndürdü: {(int)kod}\n{detay}"
            };
        }
    }
}