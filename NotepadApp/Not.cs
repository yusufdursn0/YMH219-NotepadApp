namespace NotepadApp
{
    /// <summary>
    /// Tek bir notu temsil eder. JSON'a bu sinifin ozellikleri yazilir.
    /// </summary>
    public class Not
    {
        public Guid Id { get; set; }
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public string Kategori { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // JSON'dan okurken parametresiz yapici gerekiyor
        public Not()
        {
            Id = Guid.NewGuid();
            Baslik = "";
            Icerik = "";
            Kategori = "";
            OlusturmaTarihi = DateTime.Now;
            DuzenlemeTarihi = DateTime.Now;
        }

        public Not(string baslik, string icerik, string kategori) : this()
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = kategori;
        }

        public void Guncelle(string baslik, string icerik, string kategori)
        {
            Baslik = baslik;
            Icerik = icerik;
            Kategori = kategori;
            DuzenlemeTarihi = DateTime.Now;
        }

        // ListBox'ta gorunen metin
        public override string ToString()
        {
            string kategori = Kategori == "" ? "" : "[" + Kategori + "] ";
            return kategori + Baslik + "   (" + DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm") + ")";
        }
    }
}
