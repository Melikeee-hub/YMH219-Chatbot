using System.Text.Json.Serialization;

namespace YMH219_Chatbot
{
    public class Mesaj
    {
        [JsonPropertyName("role")]
        public string Rol { get; set; } = "";

        [JsonPropertyName("content")]
        public string Icerik { get; set; } = "";
    }
}