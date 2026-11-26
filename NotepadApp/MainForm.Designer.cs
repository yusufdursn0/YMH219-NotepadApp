namespace NotepadApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            mnuDosya = new ToolStripMenuItem();
            mnuYeni = new ToolStripMenuItem();
            mnuKaydet = new ToolStripMenuItem();
            mnuDisaAktar = new ToolStripMenuItem();
            mnuAyrac1 = new ToolStripSeparator();
            mnuDosyaAc = new ToolStripMenuItem();
            mnuFarkliKaydet = new ToolStripMenuItem();
            mnuAyrac2 = new ToolStripSeparator();
            mnuCikis = new ToolStripMenuItem();
            mnuNot = new ToolStripMenuItem();
            mnuSil = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            lblDurum = new ToolStripStatusLabel();
            grpNotlar = new GroupBox();
            lblNotSayisi = new Label();
            lstNotlar = new ListBox();
            cmbKategoriFiltre = new ComboBox();
            lblKategoriFiltre = new Label();
            txtAra = new TextBox();
            lblAra = new Label();
            grpEditor = new GroupBox();
            btnDisaAktar = new Button();
            btnSil = new Button();
            btnKaydet = new Button();
            btnYeni = new Button();
            rtbIcerik = new RichTextBox();
            lblTarih = new Label();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            txtBaslik = new TextBox();
            lblBaslik = new Label();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpNotlar.SuspendLayout();
            grpEditor.SuspendLayout();
            SuspendLayout();
            //
            // menuStrip1
            //
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuNot });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(900, 24);
            menuStrip1.TabIndex = 0;
            //
            // mnuDosya
            //
            mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuYeni, mnuKaydet, mnuDisaAktar, mnuAyrac1, mnuDosyaAc, mnuFarkliKaydet, mnuAyrac2, mnuCikis });
            mnuDosya.Name = "mnuDosya";
            mnuDosya.Text = "&Dosya";
            //
            // mnuYeni
            //
            mnuYeni.Name = "mnuYeni";
            mnuYeni.ShortcutKeys = Keys.Control | Keys.N;
            mnuYeni.Text = "Yeni Not";
            mnuYeni.Click += btnYeni_Click;
            //
            // mnuKaydet
            //
            mnuKaydet.Name = "mnuKaydet";
            mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
            mnuKaydet.Text = "Notu Kaydet";
            mnuKaydet.Click += btnKaydet_Click;
            //
            // mnuDisaAktar
            //
            mnuDisaAktar.Name = "mnuDisaAktar";
            mnuDisaAktar.ShortcutKeys = Keys.Control | Keys.E;
            mnuDisaAktar.Text = "Secili Notu .txt Olarak Disa Aktar...";
            mnuDisaAktar.Click += btnDisaAktar_Click;
            //
            // mnuDosyaAc
            //
            mnuDosyaAc.Name = "mnuDosyaAc";
            mnuDosyaAc.ShortcutKeys = Keys.Control | Keys.O;
            mnuDosyaAc.Text = "Not Dosyasi Ac (JSON)...";
            mnuDosyaAc.Click += mnuDosyaAc_Click;
            //
            // mnuFarkliKaydet
            //
            mnuFarkliKaydet.Name = "mnuFarkliKaydet";
            mnuFarkliKaydet.Text = "Notlari Farkli Kaydet (JSON)...";
            mnuFarkliKaydet.Click += mnuFarkliKaydet_Click;
            //
            // mnuCikis
            //
            mnuCikis.Name = "mnuCikis";
            mnuCikis.Text = "Cikis";
            mnuCikis.Click += mnuCikis_Click;
            //
            // mnuNot
            //
            mnuNot.DropDownItems.AddRange(new ToolStripItem[] { mnuSil });
            mnuNot.Name = "mnuNot";
            mnuNot.Text = "&Not";
            //
            // mnuSil
            //
            mnuSil.Name = "mnuSil";
            mnuSil.Text = "Secili Notu Sil";
            mnuSil.Click += btnSil_Click;
            //
            // statusStrip1
            //
            statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
            statusStrip1.Location = new Point(0, 538);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(900, 22);
            statusStrip1.TabIndex = 3;
            //
            // lblDurum
            //
            lblDurum.Name = "lblDurum";
            lblDurum.Text = "Hazir";
            //
            // grpNotlar
            //
            grpNotlar.Controls.Add(lblNotSayisi);
            grpNotlar.Controls.Add(lstNotlar);
            grpNotlar.Controls.Add(cmbKategoriFiltre);
            grpNotlar.Controls.Add(lblKategoriFiltre);
            grpNotlar.Controls.Add(txtAra);
            grpNotlar.Controls.Add(lblAra);
            grpNotlar.Location = new Point(12, 32);
            grpNotlar.Name = "grpNotlar";
            grpNotlar.Size = new Size(300, 498);
            grpNotlar.TabIndex = 1;
            grpNotlar.TabStop = false;
            grpNotlar.Text = "Notlar";
            //
            // lblAra
            //
            lblAra.AutoSize = true;
            lblAra.Location = new Point(10, 27);
            lblAra.Name = "lblAra";
            lblAra.Text = "Ara:";
            //
            // txtAra
            //
            txtAra.Location = new Point(75, 23);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Baslik, icerik veya kategoride ara";
            txtAra.Size = new Size(215, 23);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;
            //
            // lblKategoriFiltre
            //
            lblKategoriFiltre.AutoSize = true;
            lblKategoriFiltre.Location = new Point(10, 58);
            lblKategoriFiltre.Name = "lblKategoriFiltre";
            lblKategoriFiltre.Text = "Kategori:";
            //
            // cmbKategoriFiltre
            //
            cmbKategoriFiltre.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategoriFiltre.Location = new Point(75, 54);
            cmbKategoriFiltre.Name = "cmbKategoriFiltre";
            cmbKategoriFiltre.Size = new Size(215, 23);
            cmbKategoriFiltre.TabIndex = 1;
            cmbKategoriFiltre.SelectedIndexChanged += cmbKategoriFiltre_SelectedIndexChanged;
            //
            // lstNotlar
            //
            lstNotlar.HorizontalScrollbar = true;
            lstNotlar.IntegralHeight = false;
            lstNotlar.Location = new Point(10, 88);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(280, 375);
            lstNotlar.TabIndex = 2;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            //
            // lblNotSayisi
            //
            lblNotSayisi.AutoSize = true;
            lblNotSayisi.Location = new Point(10, 470);
            lblNotSayisi.Name = "lblNotSayisi";
            lblNotSayisi.Text = "0 not";
            //
            // grpEditor
            //
            grpEditor.Controls.Add(btnDisaAktar);
            grpEditor.Controls.Add(btnSil);
            grpEditor.Controls.Add(btnKaydet);
            grpEditor.Controls.Add(btnYeni);
            grpEditor.Controls.Add(rtbIcerik);
            grpEditor.Controls.Add(lblTarih);
            grpEditor.Controls.Add(cmbKategori);
            grpEditor.Controls.Add(lblKategori);
            grpEditor.Controls.Add(txtBaslik);
            grpEditor.Controls.Add(lblBaslik);
            grpEditor.Location = new Point(322, 32);
            grpEditor.Name = "grpEditor";
            grpEditor.Size = new Size(566, 498);
            grpEditor.TabIndex = 2;
            grpEditor.TabStop = false;
            grpEditor.Text = "Not";
            //
            // lblBaslik
            //
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(10, 27);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "Baslik:";
            //
            // txtBaslik
            //
            txtBaslik.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtBaslik.Location = new Point(75, 22);
            txtBaslik.MaxLength = 100;
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(480, 27);
            txtBaslik.TabIndex = 0;
            txtBaslik.TextChanged += Editor_TextChanged;
            //
            // lblKategori
            //
            lblKategori.AutoSize = true;
            lblKategori.Location = new Point(10, 62);
            lblKategori.Name = "lblKategori";
            lblKategori.Text = "Kategori:";
            //
            // cmbKategori
            //
            cmbKategori.Location = new Point(75, 58);
            cmbKategori.MaxLength = 30;
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(200, 23);
            cmbKategori.TabIndex = 1;
            cmbKategori.TextChanged += Editor_TextChanged;
            //
            // lblTarih
            //
            lblTarih.AutoSize = true;
            lblTarih.ForeColor = Color.DimGray;
            lblTarih.Location = new Point(290, 54);
            lblTarih.Name = "lblTarih";
            lblTarih.Text = "Yeni not";
            //
            // rtbIcerik
            //
            rtbIcerik.AcceptsTab = true;
            rtbIcerik.Font = new Font("Segoe UI", 10.5F);
            rtbIcerik.Location = new Point(10, 92);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(545, 350);
            rtbIcerik.TabIndex = 2;
            rtbIcerik.Text = "";
            rtbIcerik.TextChanged += Editor_TextChanged;
            //
            // btnYeni
            //
            btnYeni.Location = new Point(10, 452);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(120, 34);
            btnYeni.TabIndex = 3;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = true;
            btnYeni.Click += btnYeni_Click;
            //
            // btnKaydet
            //
            btnKaydet.Location = new Point(136, 452);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(120, 34);
            btnKaydet.TabIndex = 4;
            btnKaydet.Text = "Kaydet";
            btnKaydet.UseVisualStyleBackColor = true;
            btnKaydet.Click += btnKaydet_Click;
            //
            // btnSil
            //
            btnSil.Location = new Point(262, 452);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(120, 34);
            btnSil.TabIndex = 5;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            //
            // btnDisaAktar
            //
            btnDisaAktar.Location = new Point(395, 452);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(160, 34);
            btnDisaAktar.TabIndex = 6;
            btnDisaAktar.Text = ".txt Olarak Disa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(grpEditor);
            Controls.Add(grpNotlar);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH219 - Not Defteri";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            grpNotlar.ResumeLayout(false);
            grpNotlar.PerformLayout();
            grpEditor.ResumeLayout(false);
            grpEditor.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuDosya;
        private ToolStripMenuItem mnuYeni;
        private ToolStripMenuItem mnuKaydet;
        private ToolStripMenuItem mnuDisaAktar;
        private ToolStripSeparator mnuAyrac1;
        private ToolStripMenuItem mnuDosyaAc;
        private ToolStripMenuItem mnuFarkliKaydet;
        private ToolStripSeparator mnuAyrac2;
        private ToolStripMenuItem mnuCikis;
        private ToolStripMenuItem mnuNot;
        private ToolStripMenuItem mnuSil;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel lblDurum;
        private GroupBox grpNotlar;
        private Label lblNotSayisi;
        private ListBox lstNotlar;
        private ComboBox cmbKategoriFiltre;
        private Label lblKategoriFiltre;
        private TextBox txtAra;
        private Label lblAra;
        private GroupBox grpEditor;
        private Button btnDisaAktar;
        private Button btnSil;
        private Button btnKaydet;
        private Button btnYeni;
        private RichTextBox rtbIcerik;
        private Label lblTarih;
        private ComboBox cmbKategori;
        private Label lblKategori;
        private TextBox txtBaslik;
        private Label lblBaslik;
    }
}
