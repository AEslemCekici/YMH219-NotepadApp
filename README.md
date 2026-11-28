# YMH219-NotepadApp — Not Defteri Uygulaması

Notları bilgisayarda kalıcı olarak saklayan bir Windows Forms not defteri uygulaması.
Notlar JSON biçiminde bir dosyaya serileştirilerek kaydedilir ve uygulama her açıldığında otomatik olarak geri yüklenir.

Bu proje, **Nesne Tabanlı Programlama (YMH 219)** dersi ek uygulama ödevi kapsamında geliştirilmiştir.

## Kullanılan Teknolojiler

- C# / .NET
- Windows Forms
- System.IO (`File`, `StreamWriter`) — dosya işlemleri
- System.Text.Json — serileştirme (.NET ile birlikte gelir, ek NuGet paketi gerekmez)

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza indirin: `git clone https://github.com/KULLANICI-ADI/YMH219-NotepadApp.git`
   ya da GitHub'da **Code → Download ZIP** ile indirip klasöre çıkarın.
2. `YMH219-NotepadApp.sln` dosyasını Visual Studio ile açın.
   (Visual Studio'da **.NET masaüstü geliştirme** iş yükü kurulu olmalıdır.)
3. **F5** tuşuna basarak veya üstteki **▶ Başlat** düğmesiyle uygulamayı çalıştırın.

## Uygulamanın Özellikleri

- Başlık ve içerikten oluşan **not ekleme**
- Notları soldaki listede **listeleme**
- Listeden seçilen notu **düzenleme**
- Onay penceresiyle **not silme**
- Her notun **oluşturma** ve **son düzenleme** tarihinin tutulması ve gösterilmesi
- Notların her ekleme/düzenleme/silme işleminden sonra **JSON dosyasına otomatik kaydedilmesi**
- Uygulama açılışında notların dosyadan **otomatik yüklenmesi**
- Seçili notu **.txt dosyası olarak dışa aktarma**
- Hata kontrolleri:
  - Başlık boşken kaydetme engellenir
  - Not seçilmeden silme/dışa aktarma yapılırsa kullanıcı uyarılır
  - Not dosyası yoksa boş listeyle başlanır
  - Not dosyası bozuksa uygulama çökmeden kullanıcıya bilgi verilir
  - Dosya okuma/yazma hataları kullanıcıya mesajla bildirilir

## Proje Yapısı

| Dosya | Açıklama |
|---|---|
| `Not.cs` | Bir notu temsil eden sınıf (Başlık, İçerik, Oluşturma ve Düzenleme Tarihi) |
| `NotDeposu.cs` | Notları JSON dosyasına kaydetme ve dosyadan yükleme işlerinden sorumlu sınıf |
| `Form1.cs` | Ana form: arayüz olayları ve not yönetimi (`List<Not>` koleksiyonu) |

## Ekran Görüntüleri

**Ana ekran**

![Ana ekran](screenshots/ana-ekran.png)

**Silme onayı**

![Silme onayı](screenshots/silme-onayi.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Notlar, uygulamanın çalıştığı klasördeki `notlar.json` dosyasında tutulur (`bin\Debug\...` altında). Proje farklı bir klasörden çalıştırılırsa notlar o klasörde ayrı tutulur.
- Not dosyası bozuk olduğunda uygulama boş listeyle açılır; bir sonraki kayıtta bozuk dosyanın üzerine yazılır.
- İçerik düz metindir, biçimlendirme (kalın, renk vb.) desteklenmez.
- Gelecekte eklenebilecekler: başlığa/içeriğe göre arama, kategori/etiket desteği.

## Geliştirici

- **Ad Soyad:** Ayşe Eslem Çekici
- **Öğrenci No:** 250541026