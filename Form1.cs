namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        // ---------- ALANLAR (sınıfın verileri) ----------

        // Tüm notları tutan koleksiyon (föydeki "List<Not>" gereksinimi)
        private List<Not> notlar = new List<Not>();

        // Şu an ekranda açık olan not. Yeni not yazılıyorsa null olur.
        private Not? seciliNot = null;

        public Form1()
        {
            InitializeComponent();
        }

        // ---------- OLAY METOTLARI (butonlara basılınca çalışır) ----------

        private void btnYeni_Click(object sender, EventArgs e)
        {
            FormuTemizle();
            lblDurum.Text = "Yeni not yazabilirsiniz.";
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // 1) Kontrol: Başlık boşsa kaydetme, kullanıcıyı uyar
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen notun başlığını girin.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return; // metottan çık, aşağıdaki kodlar çalışmasın
            }

            // 2) Yeni not mu, var olan notun düzenlenmesi mi?
            if (seciliNot == null)
            {
                // Yeni not: Not sınıfından yeni bir nesne üret
                Not yeniNot = new Not();
                yeniNot.Baslik = txtBaslik.Text.Trim();
                yeniNot.Icerik = txtIcerik.Text;
                yeniNot.OlusturmaTarihi = DateTime.Now;
                yeniNot.DuzenlemeTarihi = DateTime.Now;

                notlar.Add(yeniNot);   // koleksiyona ekle
                seciliNot = yeniNot;   // artık ekrandaki not bu
                lblDurum.Text = "Not eklendi.";
            }
            else
            {
                // Var olan not: sadece bilgilerini güncelle
                seciliNot.Baslik = txtBaslik.Text.Trim();
                seciliNot.Icerik = txtIcerik.Text;
                seciliNot.DuzenlemeTarihi = DateTime.Now;
                lblDurum.Text = "Not güncellendi.";
            }

            ListeyiYenile();
            TarihleriGoster();
        }

        // ---------- YARDIMCI METOTLAR (tekrar eden işler) ----------

        // ListBox'ı "notlar" listesine göre baştan doldurur
        private void ListeyiYenile()
        {
            lstNotlar.Items.Clear();
            foreach (Not birNot in notlar)
            {
                lstNotlar.Items.Add(birNot); // ekranda ToString() yani Başlık görünür
            }

            if (seciliNot != null)
            {
                lstNotlar.SelectedItem = seciliNot; // açık notu listede seçili göster
            }
        }

        // Seçili notun tarihlerini alttaki yazıya basar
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

        // Ekranı yeni not yazmaya hazır hâle getirir
        private void FormuTemizle()
        {
            seciliNot = null;
            lstNotlar.ClearSelected();
            txtBaslik.Clear();
            txtIcerik.Clear();
            TarihleriGoster();
            txtBaslik.Focus(); // imleci başlık kutusuna koy
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Seçilen öğe bir Not nesnesiyse onu "secilen" adıyla al
            if (lstNotlar.SelectedItem is Not secilen)
            {
                seciliNot = secilen;              // artık ekrandaki not bu
                txtBaslik.Text = secilen.Baslik;  // başlığı kutuya yaz
                txtIcerik.Text = secilen.Icerik;  // içeriği kutuya yaz
                TarihleriGoster();                // tarihleri alttaki yazıya bas
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            // Seçili not yoksa silinecek bir şey yok, kullanıcıyı uyar
            if (seciliNot == null)
            {
                MessageBox.Show("Silmek için listeden bir not seçin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Yanlışlıkla silmeye karşı onay iste
            DialogResult cevap = MessageBox.Show(
                "\"" + seciliNot.Baslik + "\" notu silinsin mi?", "Silme Onayı",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            // Kullanıcı "Evet" dediyse sil
            if (cevap == DialogResult.Yes)
            {
                notlar.Remove(seciliNot); // notu koleksiyondan çıkar
                FormuTemizle();           // kutuları boşalt
                ListeyiYenile();          // listeyi güncelle
                lblDurum.Text = "Not silindi.";
            }
        }
    }
}