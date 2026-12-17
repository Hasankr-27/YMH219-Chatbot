using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace YMH219_Chatbot
{
    // Konuşma geçmişini %APPDATA%\YMH219-Chatbot\gecmis.json dosyasında saklar
    public static class GecmisDeposu
    {
        private record KayitliMesaj(string Rol, string Icerik);

        private static readonly string klasor = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Chatbot");

        private static readonly string dosya = Path.Combine(klasor, "gecmis.json");

        private static readonly JsonSerializerOptions secenek = new()
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping   // Türkçe karakterler bozulmasın
        };

        public static void Kaydet(IEnumerable<ChatMesaji> mesajlar)
        {
            Directory.CreateDirectory(klasor);

            var kayitlar = mesajlar.Select(m => new KayitliMesaj(m.Rol, m.Icerik)).ToList();
            string json = JsonSerializer.Serialize(kayitlar, secenek);

            // Önce geçici dosyaya yaz, sonra üzerine taşı (yarım kalan kayıt olmasın)
            string gecici = dosya + ".tmp";
            File.WriteAllText(gecici, json, Encoding.UTF8);
            File.Move(gecici, dosya, overwrite: true);
        }

        public static List<ChatMesaji> Yukle()
        {
            if (!File.Exists(dosya))
                return new List<ChatMesaji>();

            try
            {
                string json = File.ReadAllText(dosya, Encoding.UTF8);
                var kayitlar = JsonSerializer.Deserialize<List<KayitliMesaj>>(json) ?? new List<KayitliMesaj>();
                return kayitlar.Select(k => new ChatMesaji(k.Rol, k.Icerik)).ToList();
            }
            catch (JsonException)
            {
                // Dosya bozuksa silmeden yedeğe al, uygulama yine açılsın
                string yedek = Path.Combine(klasor, $"gecmis.bozuk_{DateTime.Now:yyyyMMdd_HHmmss}.json");
                File.Move(dosya, yedek, overwrite: true);
                return new List<ChatMesaji>();
            }
            catch (IOException)
            {
                return new List<ChatMesaji>();
            }
        }
    }
}