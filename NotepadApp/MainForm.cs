using System.Text.Json;

namespace NotepadApp
{
    public partial class MainForm : Form
    {
        private const string TumKategoriler = "(Tum kategoriler)";

        private readonly NotYoneticisi yonetici = new NotYoneticisi(NotYoneticisi.VarsayilanDosyaYolu);

        private Not seciliNot;              // editorde acik olan not (yeni notta null)
        private bool degisiklikVar = false; // kaydedilmemis degisiklik var mi
        private bool yukleniyor = false;    // kod ile kutulari doldururken TextChanged'i yok saymak icin

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            NotlariDosyadanYukle();
            YeniNotAc();
        }

        #region Dosya islemleri

        private void NotlariDosyadanYukle()
        {
            try
            {
                yonetici.Yukle();
                DurumYaz(yonetici.Notlar.Count + " not yuklendi: " + yonetici.DosyaYolu);
            }
            catch (FileNotFoundException)
            {
                // ilk calistirmada dosya yok, sorun degil
                DurumYaz("Not dosyasi bulunamadi, ilk kayitta olusturulacak: " + yonetici.DosyaYolu);
            }
            catch (JsonException)
            {
                string yedek = yonetici.BozukDosyayiYedekle();
                MessageBox.Show("Not dosyasi bozuk oldugu icin okunamadi.\n\nEski dosya su adla yedeklendi:\n" + yedek +
                    "\n\nUygulama bos not listesiyle devam edecek.", "Dosya Bozuk", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DurumYaz("Bozuk dosya yedeklendi, bos listeyle baslandi.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Notlar yuklenirken hata olustu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ListeyiYenile();
        }

        // Her ekleme/duzenleme/silmeden sonra otomatik kaydetme
        private bool DosyayaYaz()
        {
            try
            {
                yonetici.Kaydet();
                DurumYaz("Kaydedildi (" + DateTime.Now.ToString("HH:mm:ss") + "): " + yonetici.DosyaYolu);
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Dosyaya yazma izni yok:\n" + yonetici.DosyaYolu, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Dosya yazilirken hata olustu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        private void mnuFarkliKaydet_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "JSON dosyasi (*.json)|*.json";
                dialog.FileName = "notlar.json";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                yonetici.DosyaYolunuDegistir(dialog.FileName);
                DosyayaYaz();
            }
        }

        private void mnuDosyaAc_Click(object sender, EventArgs e)
        {
            if (!DegisiklikleriSor())
                return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "JSON dosyasi (*.json)|*.json|Tum dosyalar (*.*)|*.*";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                string eskiYol = yonetici.DosyaYolu;
                yonetici.DosyaYolunuDegistir(dialog.FileName);
                try
                {
                    yonetici.Yukle();
                    DurumYaz(yonetici.Notlar.Count + " not yuklendi: " + yonetici.DosyaYolu);
                }
                catch (JsonException)
                {
                    yonetici.DosyaYolunuDegistir(eskiYol);
                    MessageBox.Show("Secilen dosya gecerli bir not dosyasi degil.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                catch (Exception ex)
                {
                    yonetici.DosyaYolunuDegistir(eskiYol);
                    MessageBox.Show("Dosya acilamadi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                ListeyiYenile();
                YeniNotAc();
            }
        }

        private void DisaAktar()
        {
            if (seciliNot == null)
            {
                MessageBox.Show("Disa aktarmak icin once listeden kaydedilmis bir not secin.", "Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Metin dosyasi (*.txt)|*.txt";
                dialog.FileName = DosyaAdinaUygun(seciliNot.Baslik) + ".txt";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    NotYoneticisi.TxtOlarakDisaAktar(seciliNot, dialog.FileName);
                    DurumYaz("Not disa aktarildi: " + dialog.FileName);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Disa aktarma basarisiz: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private static string DosyaAdinaUygun(string ad)
        {
            foreach (char c in Path.GetInvalidFileNameChars())
                ad = ad.Replace(c, '_');
            return ad == "" ? "not" : ad;
        }

        #endregion

        #region Not islemleri

        private void YeniNotAc()
        {
            seciliNot = null;
            yukleniyor = true;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            cmbKategori.Text = "";
            lblTarih.Text = "Yeni not (henuz kaydedilmedi)";
            yukleniyor = false;

            degisiklikVar = false;
            lstNotlar.ClearSelected();
            btnSil.Enabled = false;
            btnDisaAktar.Enabled = false;
            txtBaslik.Focus();
        }

        private void NotuEditordeGoster(Not not)
        {
            seciliNot = not;
            yukleniyor = true;
            txtBaslik.Text = not.Baslik;
            rtbIcerik.Text = not.Icerik;
            cmbKategori.Text = not.Kategori;
            lblTarih.Text = "Olusturma: " + not.OlusturmaTarihi.ToString("dd.MM.yyyy HH:mm") +
                            "     Son duzenleme: " + not.DuzenlemeTarihi.ToString("dd.MM.yyyy HH:mm");
            yukleniyor = false;

            degisiklikVar = false;
            btnSil.Enabled = true;
            btnDisaAktar.Enabled = true;
        }

        private bool NotuKaydet()
        {
            string baslik = txtBaslik.Text.Trim();
            if (baslik == "")
            {
                MessageBox.Show("Not basligi bos olamaz.", "Uyari", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return false;
            }

            string kategori = cmbKategori.Text.Trim();

            if (seciliNot == null)
            {
                seciliNot = new Not(baslik, rtbIcerik.Text, kategori);
                yonetici.Ekle(seciliNot);
            }
            else
            {
                seciliNot.Guncelle(baslik, rtbIcerik.Text, kategori);
            }

            degisiklikVar = false;
            DosyayaYaz();

            Not kaydedilen = seciliNot;
            ListeyiYenile();
            lstNotlar.SelectedItem = kaydedilen;   // kaydedilen not secili kalsin
            NotuEditordeGoster(kaydedilen);
            return true;
        }

        private void NotuSil()
        {
            if (seciliNot == null)
                return;

            DialogResult cevap = MessageBox.Show("\"" + seciliNot.Baslik + "\" notu silinsin mi?", "Sil",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            yonetici.Sil(seciliNot);
            DosyayaYaz();
            ListeyiYenile();
            YeniNotAc();
        }

        /// <summary>
        /// Kaydedilmemis degisiklik varsa kullaniciya sorar. Islem devam edebilirse true doner.
        /// </summary>
        private bool DegisiklikleriSor()
        {
            if (!degisiklikVar)
                return true;

            DialogResult cevap = MessageBox.Show("Kaydedilmemis degisiklikler var. Kaydedilsin mi?", "Not Defteri",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (cevap == DialogResult.Cancel)
                return false;
            if (cevap == DialogResult.Yes)
                return NotuKaydet();

            degisiklikVar = false;
            return true;
        }

        #endregion

        #region Liste, arama ve filtre

        private void ListeyiYenile()
        {
            string seciliKategori = cmbKategoriFiltre.SelectedItem as string;
            if (seciliKategori == TumKategoriler)
                seciliKategori = "";

            yukleniyor = true;

            // kategori listelerini guncelle
            cmbKategoriFiltre.Items.Clear();
            cmbKategoriFiltre.Items.Add(TumKategoriler);
            string editordekiKategori = cmbKategori.Text;
            cmbKategori.Items.Clear();
            foreach (string k in yonetici.Kategoriler())
            {
                cmbKategoriFiltre.Items.Add(k);
                cmbKategori.Items.Add(k);
            }
            cmbKategori.Text = editordekiKategori;

            if (!string.IsNullOrEmpty(seciliKategori) && cmbKategoriFiltre.Items.Contains(seciliKategori))
                cmbKategoriFiltre.SelectedItem = seciliKategori;
            else
                cmbKategoriFiltre.SelectedIndex = 0;

            string filtre = cmbKategoriFiltre.SelectedIndex == 0 ? "" : (string)cmbKategoriFiltre.SelectedItem;

            lstNotlar.Items.Clear();
            foreach (Not not in yonetici.Ara(txtAra.Text, filtre))
                lstNotlar.Items.Add(not);

            yukleniyor = false;

            lblNotSayisi.Text = lstNotlar.Items.Count + " / " + yonetici.Notlar.Count + " not gosteriliyor";
        }

        private void txtAra_TextChanged(object sender, EventArgs e)
        {
            if (!yukleniyor)
                ListeyiYenile();
        }

        private void cmbKategoriFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!yukleniyor)
                ListeyiYenile();
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor)
                return;

            Not secilen = lstNotlar.SelectedItem as Not;
            if (secilen == null || secilen == seciliNot)
                return;

            if (!DegisiklikleriSor())
            {
                // vazgecildi, eski secime don
                yukleniyor = true;
                if (seciliNot != null && lstNotlar.Items.Contains(seciliNot))
                    lstNotlar.SelectedItem = seciliNot;
                else
                    lstNotlar.ClearSelected();
                yukleniyor = false;
                return;
            }

            NotuEditordeGoster(secilen);
        }

        #endregion

        #region Buton ve menu olaylari

        private void Editor_TextChanged(object sender, EventArgs e)
        {
            if (!yukleniyor)
                degisiklikVar = true;
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            if (DegisiklikleriSor())
                YeniNotAc();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            NotuKaydet();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            NotuSil();
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            DisaAktar();
        }

        private void mnuCikis_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!DegisiklikleriSor())
                e.Cancel = true;
        }

        #endregion

        private void DurumYaz(string mesaj)
        {
            lblDurum.Text = mesaj;
        }
    }
}
