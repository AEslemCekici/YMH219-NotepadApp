using System.Text.Json;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        // Tüm notlar
        private List<Not> notlar = new List<Not>();

        // Ekranda açık olan not (yeni not yazılıyorsa null)
        private Not? seciliNot = null;

        // Dosya işlerini yapan nesne. Dosya, programın çalıştığı klasörde "notlar.json"
        private NotDeposu depo = new NotDeposu(Path.Combine(Application.StartupPath, "notlar.json"));

        public Form1()
        {
            InitializeComponent();
            NotlariYukle(); // program açılınca notları dosyadan yükle
        }

        // ---------- BUTON VE LİSTE OLAYLARI ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            lblDurum.Text = "Yeni not yazabilirsiniz.";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen notun başlığını girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            if (seciliNot == null)
            {
                Not yeniNot = new Not();
                yeniNot.Baslik = txtBaslik.Text.Trim();
                yeniNot.Icerik = txtIcerik.Text;
                yeniNot.OlusturmaTarihi = DateTime.Now;
                yeniNot.DuzenlemeTarihi = DateTime.Now;

                notlar.Add(yeniNot);
                seciliNot = yeniNot;
                lblDurum.Text = "Not eklendi.";
            }
            else
            {
                seciliNot.Baslik = txtBaslik.Text.Trim();
                seciliNot.Icerik = txtIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
                lblDurum.Text = "Not güncellendi.";
            }

            DosyayaKaydet(); // YENİ: her kayıtta dosyaya da yaz
            ListeyiYenile();
            TarihleriGoster();
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                txtIcerik.Text = secilen.Icerik;
                TarihleriGoster();
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult cevap = MessageBox.Show(
                "\"" + seciliNot.Baslik + "\" notu silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (cevap == DialogResult.Yes)
            {
                notlar.Remove(seciliNot);
                DosyayaKaydet(); // YENİ: silme işlemini dosyaya da yansıt
                FormuTemizle();
                ListeyiYenile();
                lblDurum.Text = "Not silindi.";
            }
        }

        // ---------- DOSYA İŞLEMLERİ (YENİ) ----------

        // Notları dosyadan yükler. Dosya bozuksa programı çökertmeden kullanıcıyı uyarır.
        private void NotlariYukle()
        {
            try
            {
                notlar = depo.Yukle();
                ListeyiYenile();
                lblDurum.Text = notlar.Count + " not yüklendi.";
            }
            catch (JsonException)
            {
                MessageBox.Show("Not dosyası bozuk olduğu için okunamadı.\nBoş bir not listesiyle başlanıyor.",
                    "Dosya Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                notlar = new List<Not>();
                lblDurum.Text = "Not dosyası okunamadı.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yüklenirken bir hata oluştu:\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                notlar = new List<Not>();
                lblDurum.Text = "Notlar yüklenemedi.";
            }
        }

        // Notları dosyaya kaydeder. Hata olursa kullanıcıya bildirir.
        private void DosyayaKaydet()
        {
            try
            {
                depo.Kaydet(notlar);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar dosyaya kaydedilemedi:\n" + ex.Message,
                    "Kayıt Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- YARDIMCI METOTLAR ----------

        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not birNot in notlar)
            {
                lstNotlar.Items.Add(birNot);
            }

            if (seciliNot != null)
            {
                lstNotlar.SelectedItem = seciliNot;
            }
        }

        private void TarihleriGoster()
        {
            if (seciliNot == null)
            {
                lblTarih.Text = "Oluşturma: -   Düzenleme: -";
            }
            else
            {
                lblTarih.Text = "Oluşturma: " + seciliNot.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm")
                              + "   Düzenleme: " + seciliNot.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
            }
        }

        private void FormuTemizle()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            txtIcerik.Clear();
            TarihleriGoster();
            txtBaslik.Focus();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            // Seçili not yoksa uyar
            if (seciliNot == null)
            {
                MessageBox.Show("Dışa aktarmak için listeden bir not seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Başlıkta dosya adında kullanılamayan karakterler varsa (/ \ : ? vb.) "_" ile değiştir
            string dosyaAdi = seciliNot.Baslik;
            foreach (char karakter in Path.GetInvalidFileNameChars())
            {
                dosyaAdi = dosyaAdi.Replace(karakter, '_');
            }

            // "Farklı Kaydet" penceresi
            using SaveFileDialog kaydetPenceresi = new SaveFileDialog();
            kaydetPenceresi.Title = "Notu .txt olarak dışa aktar";
            kaydetPenceresi.Filter = "Metin Dosyası (*.txt)|*.txt";
            kaydetPenceresi.FileName = dosyaAdi + ".txt";

            // Kullanıcı "Kaydet"e bastıysa dosyayı yaz
            if (kaydetPenceresi.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (StreamWriter yazici = new StreamWriter(kaydetPenceresi.FileName))
                    {
                        yazici.WriteLine("Başlık: " + seciliNot.Baslik);
                        yazici.WriteLine("Oluşturma: " + seciliNot.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                        yazici.WriteLine("Düzenleme: " + seciliNot.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                        yazici.WriteLine("----------------------------------------");
                        yazici.WriteLine(seciliNot.Icerik);
                    }
                    lblDurum.Text = "Not dışa aktarıldı: " + Path.GetFileName(kaydetPenceresi.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Dosya yazılamadı:\n" + ex.Message, "Hata",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}