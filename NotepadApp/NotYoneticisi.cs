using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace NotepadApp
{
    /// <summary>
    /// Notlari List icinde tutan; ekleme, silme, arama, JSON'a kaydetme/yukleme
    /// ve .txt'ye disa aktarma islerini yapan sinif.
    /// </summary>
    public class NotYoneticisi
    {
        private List<Not> notlar = new List<Not>();

        private static readonly JsonSerializerOptions jsonAyarlari = new JsonSerializerOptions
        {
            WriteIndented = true,   // dosya okunakli olsun
            // Turkce karakterler ö gibi degil, oldugu gibi yazilsin
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };

        // Varsayilan kayit dosyasi: %AppData%\YMH219-NotepadApp\notlar.json
        public static string VarsayilanDosyaYolu
        {
            get
            {
                string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-NotepadApp");
                return Path.Combine(klasor, "notlar.json");
            }
        }

        public string DosyaYolu { get; private set; }

        public IReadOnlyList<Not> Notlar
        {
            get { return notlar; }
        }

        public NotYoneticisi(string dosyaYolu)
        {
            DosyaYolu = dosyaYolu;
        }

        public void Ekle(Not not)
        {
            notlar.Add(not);
        }

        public bool Sil(Not not)
        {
            return notlar.Remove(not);
        }

        /// <summary>
        /// Baslik, icerik veya kategoride arama yapar, kategori bos degilse ona gore de filtreler.
        /// </summary>
        public List<Not> Ara(string aranan, string kategori)
        {
            aranan = (aranan ?? "").Trim();

            List<Not> sonuc = new List<Not>();
            foreach (Not not in notlar)
            {
                bool metinUygun = aranan == "" ||
                    not.Baslik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    not.Icerik.Contains(aranan, StringComparison.CurrentCultureIgnoreCase) ||
                    not.Kategori.Contains(aranan, StringComparison.CurrentCultureIgnoreCase);

                bool kategoriUygun = string.IsNullOrEmpty(kategori) || not.Kategori == kategori;

                if (metinUygun && kategoriUygun)
                    sonuc.Add(not);
            }

            // en son duzenlenen en ustte
            return sonuc.OrderByDescending(n => n.DuzenlemeTarihi).ToList();
        }

        public List<string> Kategoriler()
        {
            return notlar.Select(n => n.Kategori)
                         .Where(k => k != "")
                         .Distinct()
                         .OrderBy(k => k)
                         .ToList();
        }

        /// <summary>
        /// Notlari JSON olarak dosyaya yazar (serilestirme).
        /// </summary>
        public void Kaydet()
        {
            string klasor = Path.GetDirectoryName(DosyaYolu);
            if (!string.IsNullOrEmpty(klasor))
                Directory.CreateDirectory(klasor);

            string json = JsonSerializer.Serialize(notlar, jsonAyarlari);

            // once gecici dosyaya yazip sonra degistiriyoruz, yazarken hata olursa eski dosya bozulmasin
            string geciciDosya = DosyaYolu + ".tmp";
            using (StreamWriter yazici = new StreamWriter(geciciDosya, false, Encoding.UTF8))
            {
                yazici.Write(json);
            }
            File.Move(geciciDosya, DosyaYolu, true);
        }

        /// <summary>
        /// JSON dosyasindan notlari okur (geri serilestirme).
        /// Dosya yoksa FileNotFoundException, bozuksa JsonException firlatir.
        /// </summary>
        public void Yukle()
        {
            if (!File.Exists(DosyaYolu))
                throw new FileNotFoundException("Not dosyasi bulunamadi.", DosyaYolu);

            string json;
            using (StreamReader okuyucu = new StreamReader(DosyaYolu, Encoding.UTF8))
            {
                json = okuyucu.ReadToEnd();
            }

            List<Not> okunan = JsonSerializer.Deserialize<List<Not>>(json);
            if (okunan == null)
                throw new JsonException("Dosya icerigi bos veya gecersiz.");

            // eksik alanlar null gelebilir, programin patlamamasi icin bos yapiyoruz
            foreach (Not not in okunan)
            {
                not.Baslik ??= "";
                not.Icerik ??= "";
                not.Kategori ??= "";
            }

            notlar = okunan;
        }

        /// <summary>
        /// Bozuk dosyayi .bak uzantisiyla yedekleyip bos listeyle devam etmek icin.
        /// </summary>
        public string BozukDosyayiYedekle()
        {
            string yedek = DosyaYolu + "." + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak";
            File.Copy(DosyaYolu, yedek, true);
            notlar = new List<Not>();
            return yedek;
        }

        /// <summary>
        /// Farkli bir dosyaya kaydetmek / farkli dosyadan yuklemek icin yolu degistirir.
        /// </summary>
        public void DosyaYolunuDegistir(string yeniYol)
        {
            DosyaYolu = yeniYol;
        }

        public static void TxtOlarakDisaAktar(Not not, string yol)
        {
            using (StreamWriter yazici = new StreamWriter(yol, false, Encoding.UTF8))
            {
                yazici.WriteLine(not.Baslik);
                yazici.WriteLine(new string('=', Math.Max(10, not.Baslik.Length)));
                if (not.Kategori != "")
                    yazici.WriteLine("Kategori : " + not.Kategori);
                yazici.WriteLine("Olusturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine("Duzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm"));
                yazici.WriteLine();
                yazici.Write(not.Icerik);
            }
        }
    }
}
