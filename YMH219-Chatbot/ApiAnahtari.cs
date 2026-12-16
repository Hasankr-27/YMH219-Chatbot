namespace YMH219_Chatbot
{
    // API anahtarını kaynak koda gömmeden okur
    public static class ApiAnahtari
    {
        private static string DosyaYolu => Path.Combine(AppContext.BaseDirectory, "apikey.txt");

        public static string Oku()
        {
            // 1) Ortam değişkeni varsa onu kullan
            string? anahtar = Environment.GetEnvironmentVariable("GROQ_API_KEY");

            // 2) Yoksa programın yanındaki apikey.txt dosyasına bak (.gitignore ile repoya gitmez)
            if (string.IsNullOrWhiteSpace(anahtar) && File.Exists(DosyaYolu))
                anahtar = File.ReadAllText(DosyaYolu).Trim();

            if (string.IsNullOrWhiteSpace(anahtar))
                throw new ChatException(
                    "API anahtarı bulunamadı.\n\n" +
                    "Proje klasöründe apikey.txt dosyası oluşturup içine Groq API anahtarınızı yazın " +
                    "veya GROQ_API_KEY ortam değişkenini tanımlayın.");

            return anahtar;
        }
    }
}