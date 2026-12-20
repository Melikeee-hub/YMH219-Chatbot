namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        private readonly ChatServisi _servis = new("gemma3:4b");

        public Form1()
        {
            InitializeComponent();
            btnGonder.Click += btnGonder_Click;
            btnTemizle.Click += btnTemizle_Click;
        }

        private async void btnGonder_Click(object? sender, EventArgs e)
        {
            string metin = txtMesaj.Text.Trim();
            if (metin == "") return;

            rtbSohbet.AppendText($"Sen: {metin}\n");
            txtMesaj.Clear();
            btnGonder.Enabled = btnTemizle.Enabled = false;

            try
            {
                string cevap = await _servis.MesajGonderAsync(metin);
                rtbSohbet.AppendText($"Bot: {cevap}\n\n");
                rtbSohbet.ScrollToCaret();
            }
            catch (HttpRequestException)
            {
                MessageBox.Show("Ollama'ya ulaşılamadı veya model yüklü değil.", "Bağlantı hatası");
            }
            catch (TaskCanceledException)
            {
                MessageBox.Show("Yanıt zaman aşımına uğradı.", "Zaman aşımı");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Beklenmeyen hata: " + ex.Message, "Hata");
            }
            finally
            {
                btnGonder.Enabled = btnTemizle.Enabled = true;
                txtMesaj.Focus();
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e)
        {
            _servis.GecmisiTemizle();
            rtbSohbet.Clear();
        }
    }
}