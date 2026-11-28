using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

namespace YMH219_NotepadApp
{
    // Notları JSON dosyasına kaydetmekten ve dosyadan yüklemekten sorumlu sınıf
    public class NotDeposu
    {
        // Notların kaydedileceği dosyanın tam yolu
        private readonly string dosyaYolu;

        // JSON ayarları: okunaklı (girintili) yaz, Türkçe karakterleri bozma
        private readonly JsonSerializerOptions secenekler = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        // Yapıcı metot: NotDeposu oluşturulurken dosya yolu verilir
        public NotDeposu(string dosyaYolu)
        {
            this.dosyaYolu = dosyaYolu;
        }

        // Not listesini JSON'a çevirip dosyaya yazar (serileştirme)
        public void Kaydet(List<Not> notlar)
        {
            string json = JsonSerializer.Serialize(notlar, secenekler);
            File.WriteAllText(dosyaYolu, json);
        }

        // Dosyayı okuyup JSON'dan not listesine çevirir (ters serileştirme)
        public List<Not> Yukle()
        {
            // Dosya yoksa (ilk açılış) boş liste döndür
            if (!File.Exists(dosyaYolu))
            {
                return new List<Not>();
            }

            string json = File.ReadAllText(dosyaYolu);
            List<Not>? notlar = JsonSerializer.Deserialize<List<Not>>(json);

            // Dosya boşsa ya da "null" içeriyorsa yine boş liste döndür
            return notlar ?? new List<Not>();
        }
    }
}