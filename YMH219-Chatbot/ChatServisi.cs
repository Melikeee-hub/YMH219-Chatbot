using System.Text;
using System.Text.Json;

namespace YMH219_Chatbot
{
    public class ChatServisi
    {
        private const string Adres = "http://localhost:11434/api/chat";
        private static readonly HttpClient _http = new() { Timeout = TimeSpan.FromMinutes(5) };
        private readonly List<Mesaj> _gecmis = new();
        private readonly string _model;

        public ChatServisi(string model)
        {
            _model = model;
        }

        public async Task<string> MesajGonderAsync(string metin)
        {
            var kullaniciMesaji = new Mesaj { Rol = "user", Icerik = metin };
            _gecmis.Add(kullaniciMesaji);

            try
            {
                // Modelin bağlamı koruması için tüm geçmiş gönderilir
                string govde = JsonSerializer.Serialize(
                    new { model = _model, messages = _gecmis, stream = false });
                using var icerik = new StringContent(govde, Encoding.UTF8, "application/json");

                using var yanit = await _http.PostAsync(Adres, icerik);
                yanit.EnsureSuccessStatusCode();

                using var json = JsonDocument.Parse(await yanit.Content.ReadAsStringAsync());
                string cevap = json.RootElement.GetProperty("message")
                                   .GetProperty("content").GetString() ?? "";

                _gecmis.Add(new Mesaj { Rol = "assistant", Icerik = cevap });
                return cevap;
            }
            catch
            {
                // Cevapsız kalan mesaj geçmişte kalmasın
                _gecmis.Remove(kullaniciMesaji);
                throw;
            }
        }

        public void GecmisiTemizle()
        {
            _gecmis.Clear();
        }
    }
}