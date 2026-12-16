namespace YMH219_Chatbot
{
    // Kullanıcıya gösterilebilecek sohbet / ağ hataları
    public class ChatException : Exception
    {
        public ChatException(string mesaj, Exception? icHata = null) : base(mesaj, icHata) { }
    }
}