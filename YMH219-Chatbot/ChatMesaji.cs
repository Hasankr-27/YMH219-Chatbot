using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    // Konuşmadaki tek bir mesaj. JSON'da API'nin beklediği adlarla (role, content) yazılır.
    public class ChatMesaji
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; } = "";      // "system", "user" veya "assistant"

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = "";

        public ChatMesaji() { }   // JSON'dan okurken gerekli

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}