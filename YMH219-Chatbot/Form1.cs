namespace YMH219_Chatbot
{
    public partial class Form1 : Form
    {
        // Rol adı ve ona karşılık gelen sistem talimatı
        private static readonly (string Ad, string Talimat)[] roller =
        {
            ("Genel asistan", "Sen yardımsever bir asistansın. Kullanıcının sorularını Türkçe ve açık biçimde yanıtla."),
            ("Ders asistanı", "Sen bir üniversite ders asistanısın. Kavramları adım adım ve örneklerle açıkla."),
            ("İngilizce öğretmeni", "Sen sabırlı bir İngilizce öğretmenisin. Kullanıcının İngilizce cümlelerini nazikçe düzelt, nedenini kısaca Türkçe açıkla."),
            ("Kod yardımcısı", "Sen deneyimli bir yazılım geliştiricisin. C# ve .NET konularında kısa ve çalışan kod örnekleri ver, açıklamaları Türkçe yap.")
        };

        private ChatServisi? servis;

        private readonly ComboBox cmbModel;
        private readonly ComboBox cmbRol;
        private readonly Button btnTemizle;
        private readonly RichTextBox rtbSohbet;
        private readonly TextBox txtMesaj;
        private readonly Button btnGonder;
        private readonly Label lblDurum;

        public Form1()
        {
            InitializeComponent();

            Text = "Sohbet Botu";
            ClientSize = new Size(720, 600);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Font = new Font("Segoe UI", 10);

            // ----- Üst çubuk -----
            var lblModel = new Label { Text = "Model:", AutoSize = true, Location = new Point(20, 18) };
            cmbModel = new ComboBox { Location = new Point(80, 15), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbModel.Items.AddRange(new object[] { "openai/gpt-oss-120b", "openai/gpt-oss-20b", "llama-3.1-8b-instant" });
            cmbModel.SelectedIndex = 0;

            var lblRol = new Label { Text = "Rol:", AutoSize = true, Location = new Point(330, 18) };
            cmbRol = new ComboBox { Location = new Point(370, 15), Width = 165, DropDownStyle = ComboBoxStyle.DropDownList };
            foreach (var r in roller)
                cmbRol.Items.Add(r.Ad);
            cmbRol.SelectedIndex = 0;

            btnTemizle = new Button { Text = "🗑 Temizle", Location = new Point(540, 12), Size = new Size(160, 32) };

            // ----- Sohbet alanı -----
            rtbSohbet = new RichTextBox
            {
                Location = new Point(20, 55),
                Size = new Size(680, 400),
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // ----- Mesaj yazma -----
            txtMesaj = new TextBox
            {
                Location = new Point(20, 465),
                Size = new Size(570, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Mesajınızı yazın... (Enter: gönder, Shift + Enter: yeni satır)"
            };
            btnGonder = new Button
            {
                Text = "Gönder ➤",
                Location = new Point(600, 465),
                Size = new Size(100, 80),
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            lblDurum = new Label
            {
                AutoSize = false,
                Location = new Point(20, 555),
                Size = new Size(680, 30),
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.White,
                Padding = new Padding(8, 0, 0, 0)
            };

            Controls.AddRange(new Control[] { lblModel, cmbModel, lblRol, cmbRol, btnTemizle, rtbSohbet, txtMesaj, btnGonder, lblDurum });

            // ----- Olaylar -----
            btnGonder.Click += async (s, e) => await GonderAsync();
            btnTemizle.Click += (s, e) => Temizle();
            cmbModel.SelectedIndexChanged += (s, e) =>
            {
                if (servis != null) servis.Model = cmbModel.SelectedItem!.ToString()!;
            };
            cmbRol.SelectedIndexChanged += (s, e) =>
            {
                if (servis == null) return;
                servis.SistemTalimati = roller[cmbRol.SelectedIndex].Talimat;
                SistemMesaji($"Rol değişti: {cmbRol.SelectedItem}");
            };
            txtMesaj.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;   // kutuya yeni satır eklenmesin
                    await GonderAsync();
                }
            };

            ServisiBaslat();
        }

        private void ServisiBaslat()
        {
            try
            {
                servis = new ChatServisi(ApiAnahtari.Oku())
                {
                    Model = cmbModel.SelectedItem!.ToString()!,
                    SistemTalimati = roller[cmbRol.SelectedIndex].Talimat
                };

                // Önceki sohbeti dosyadan yükle
                servis.Yukle(GecmisDeposu.Yukle());

                if (servis.Gecmis.Count > 0)
                {
                    SistemMesaji("Önceki sohbet yüklendi.");
                    foreach (var m in servis.Gecmis)
                    {
                        bool kullanici = m.Rol == "user";
                        Color renk = kullanici ? Color.RoyalBlue : Color.Black;
                        Yaz((kullanici ? "Sen" : "Bot") + "\n", renk, FontStyle.Bold);
                        Yaz(m.Icerik + "\n\n", renk, FontStyle.Regular);
                    }
                }
                else
                {
                    SistemMesaji("Merhaba! Bir mesaj yazarak sohbete başlayabilirsiniz.");
                }

                Durum("● Hazır", Color.SeaGreen);
            }
            catch (ChatException ex)
            {
                MessageBox.Show(ex.Message, "API Anahtarı Yok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SistemMesaji("API anahtarı bulunamadığı için mesaj gönderilemiyor.");
                Durum("■ API anahtarı yok", Color.Firebrick);
                btnGonder.Enabled = false;
                txtMesaj.Enabled = false;
            }
        }

        private async Task GonderAsync()
        {
            if (servis == null || !btnGonder.Enabled) return;

            string mesaj = txtMesaj.Text.Trim();
            if (mesaj == "")
            {
                Durum("⚠ Boş mesaj gönderilemez.", Color.DarkOrange);
                return;
            }

            MesajEkle("Sen", mesaj, Color.RoyalBlue);
            txtMesaj.Clear();

            btnGonder.Enabled = false;
            cmbModel.Enabled = false;
            cmbRol.Enabled = false;
            Durum("⏳ Bot yazıyor...", Color.DarkOrange);

            try
            {
                string cevap = await servis.GonderAsync(mesaj);   // beklerken pencere donmaz
                MesajEkle("Bot", cevap, Color.Black);
                GecmisiKaydet();
                Durum($"● Hazır  •  Geçmişte {servis.Gecmis.Count} mesaj", Color.SeaGreen);
            }
            catch (ChatException ex)
            {
                SistemMesaji("Hata: " + ex.Message);
                Durum("✖ " + ex.Message.Split('\n')[0], Color.Firebrick);
                txtMesaj.Text = mesaj;   // gönderilemeyen mesaj kaybolmasın
            }
            finally
            {
                btnGonder.Enabled = true;
                cmbModel.Enabled = true;
                cmbRol.Enabled = true;
                txtMesaj.Focus();
            }
        }

        private void Temizle()
        {
            if (servis == null) return;

            servis.Temizle();
            rtbSohbet.Clear();
            GecmisiKaydet();
            SistemMesaji("Sohbet temizlendi. Bot önceki mesajları artık hatırlamıyor.");
            Durum("● Hazır", Color.SeaGreen);
        }

        // ----- Geçmiş kaydetme -----

        private void GecmisiKaydet()
        {
            if (servis == null) return;

            try
            {
                GecmisDeposu.Kaydet(servis.Gecmis);
            }
            catch (IOException)
            {
                SistemMesaji("Uyarı: sohbet dosyaya kaydedilemedi.");
            }
        }

        // ----- Sohbet kutusuna yazma -----

        private void MesajEkle(string kim, string metin, Color renk)
        {
            Yaz($"{kim}  ({DateTime.Now:HH:mm})\n", renk, FontStyle.Bold);
            Yaz(metin + "\n\n", renk, FontStyle.Regular);
        }

        private void SistemMesaji(string metin)
        {
            Yaz(metin + "\n\n", Color.Gray, FontStyle.Italic);
        }

        private void Yaz(string metin, Color renk, FontStyle stil)
        {
            rtbSohbet.SelectionStart = rtbSohbet.TextLength;
            rtbSohbet.SelectionLength = 0;
            rtbSohbet.SelectionColor = renk;
            rtbSohbet.SelectionFont = new Font(rtbSohbet.Font, stil);
            rtbSohbet.AppendText(metin);
            rtbSohbet.ScrollToCaret();
        }

        private void Durum(string mesaj, Color renk)
        {
            lblDurum.Text = mesaj;
            lblDurum.BackColor = renk;
        }
    }
}