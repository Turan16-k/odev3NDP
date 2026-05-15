/****************************************************************************
**					SAKARYA ÜNİVERSİTESİ
**				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
**				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
**				   NESNEYE DAYALI PROGRAMLAMA DERSİ
**					2025-2026 BAHAR DÖNEMİ
**	
**				ÖDEV NUMARASI..........: 3
**				ÖĞRENCİ ADI............: Abdurrahman Turan Özcan
**				ÖĞRENCİ NUMARASI.......: B251210043
**                         DERSİN ALINDIĞI GRUP...: B Grubu
****************************************************************************/

using AluminyumTeklif.Models;

namespace AluminyumTeklif.Forms
{
    // Malzeme ekleme / düzenleme formu
    // ShowDialog() ile açılır, Kaydet'e basılınca DialogResult.OK döner
    public class MalzemeEkleForm : Form
    {
        // Düzenleme modunda mevcut malzeme bilgisini saklarız
        // null ise yeni ekleme modu, dolu ise düzenleme modu
        private readonly Malzeme? _mevcutMalzeme;

        // Dışarıya aktarılacak malzeme nesnesi (form kapandıktan sonra okunur)
        public Malzeme? SeciliMalzeme { get; private set; }

        // Form kontrolleri - private olarak tanımlanır, sadece bu sınıf kullanır
        private TextBox txtMalzemeAdi = null!;
        private TextBox txtMalzemeCinsi = null!;
        private TextBox txtBirim = null!;
        private NumericUpDown nudFiyat = null!;      // Ondalıklı sayı girişi
        private NumericUpDown nudStokAdedi = null!;  // Tam sayı girişi
        private TextBox txtTeminFirma = null!;

        // Constructor: malzeme null ise ekleme, değilse düzenleme modu
        public MalzemeEkleForm(Malzeme? malzeme)
        {
            _mevcutMalzeme = malzeme;
            InitializeComponent();

            // Düzenleme moduysa mevcut bilgileri forma doldur
            if (malzeme != null)
            {
                FormDoldur(malzeme);
            }
        }

        // Tüm form bileşenlerini oluşturur
        private void InitializeComponent()
        {
            // Mod değişkenini belirle: mevcut malzeme varsa düzenleme modundayız
            bool duzenlemeModuMu = _mevcutMalzeme != null;

            // Başlık çubuğu metni moda göre değişir
            Text = duzenlemeModuMu ? "Malzeme Düzenle" : "Yeni Malzeme Ekle";
            Size = new Size(440, 400);
            StartPosition = FormStartPosition.CenterParent;

            // FixedDialog: boyutu değiştirilemez, büyüt/küçült butonu yok
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            // --- ÜST BAŞLIK PANELI ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 50,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            var lblBaslik = new Label
            {
                Text = duzenlemeModuMu ? "Malzeme Düzenle" : "Yeni Malzeme Ekle",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblBaslik);

            // --- İÇERİK PANELİ (form alanları) ---
            var pnlContent = new Panel
            {
                Location = new Point(0, 50),
                Size = new Size(440, 290),
                Padding = new Padding(20, 15, 20, 10)
            };

            // TableLayoutPanel: etiket ve giriş kutuları için 2 sütunlu düzen
            // Sol sütun: etiketler, Sağ sütun: giriş kutuları
            var formDuzenleyici = new TableLayoutPanel
            {
                Location = new Point(20, 15),
                Size = new Size(390, 265),
                ColumnCount = 2,
                RowCount = 6,
                CellBorderStyle = TableLayoutPanelCellBorderStyle.None
            };
            formDuzenleyici.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130)); // Etiket sütunu sabit 130px
            formDuzenleyici.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); // Giriş sütunu kalan alanı kaplar
            for (int sayac = 0; sayac < 6; sayac++)
            {
                formDuzenleyici.RowStyles.Add(new RowStyle(SizeType.Absolute, 40)); // Her satır 40px yükseklik
            }

            // Satır 0: Malzeme Adı (* zorunlu alan)
            formDuzenleyici.Controls.Add(CreateLabel("Malzeme Adı: *"), 0, 0);
            txtMalzemeAdi = CreateTextBox();
            formDuzenleyici.Controls.Add(txtMalzemeAdi, 1, 0);

            // Satır 1: Malzeme Cinsi
            formDuzenleyici.Controls.Add(CreateLabel("Malzeme Cinsi:"), 0, 1);
            txtMalzemeCinsi = CreateTextBox();
            formDuzenleyici.Controls.Add(txtMalzemeCinsi, 1, 1);

            // Satır 2: Birim (metre, adet, kg vb.)
            formDuzenleyici.Controls.Add(CreateLabel("Birim:"), 0, 2);
            txtBirim = CreateTextBox();
            formDuzenleyici.Controls.Add(txtBirim, 1, 2);

            // Satır 3: Fiyat - NumericUpDown ile negatif sayı girilmesi engellenir
            formDuzenleyici.Controls.Add(CreateLabel("Fiyat (₺):"), 0, 3);
            nudFiyat = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 999999,
                DecimalPlaces = 2,          // 2 ondalık basamak (kuruş)
                ThousandsSeparator = true,  // Binlik ayraç göster: 1.250,00
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9f),
                Margin = new Padding(0, 5, 0, 5)
            };
            formDuzenleyici.Controls.Add(nudFiyat, 1, 3);

            // Satır 4: Stok adedi - tam sayı, negatif olamaz
            formDuzenleyici.Controls.Add(CreateLabel("Stok Adedi:"), 0, 4);
            nudStokAdedi = new NumericUpDown
            {
                Minimum = 0,
                Maximum = 99999,
                DecimalPlaces = 0,   // Tam sayı, ondalık yok
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9f),
                Margin = new Padding(0, 5, 0, 5)
            };
            formDuzenleyici.Controls.Add(nudStokAdedi, 1, 4);

            // Satır 5: Temin Firma
            formDuzenleyici.Controls.Add(CreateLabel("Temin Firma:"), 0, 5);
            txtTeminFirma = CreateTextBox();
            formDuzenleyici.Controls.Add(txtTeminFirma, 1, 5);

            pnlContent.Controls.Add(formDuzenleyici);

            // --- ALT BUTON PANELİ ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            // Kaydet butonu - moda göre farklı metin gösterir
            var btnKaydet = new Button
            {
                Text = duzenlemeModuMu ? "💾 Güncelle" : "💾 Kaydet",
                Location = new Point(180, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            // İptal butonu - formu kapatır, değişikliği kaydetmez
            var btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(300, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlBottom.Controls.AddRange([btnKaydet, btnIptal]);

            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBottom);

            // Enter tuşu Kaydet'i, Escape tuşu İptal'i tetiklesin
            AcceptButton = btnKaydet;
            CancelButton = btnIptal;
        }

        // Etiket oluşturmak için yardımcı metot
        // Aynı kodu tekrar tekrar yazmamak için bunu kullandık
        private static Label CreateLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9f),
                Margin = new Padding(0, 5, 5, 5)
            };
        }

        // TextBox oluşturmak için yardımcı metot
        private static TextBox CreateTextBox()
        {
            return new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9f),
                Margin = new Padding(0, 5, 0, 5)
            };
        }

        // Düzenleme modunda mevcut malzeme bilgilerini forma yükler
        private void FormDoldur(Malzeme mevcutMalzemeNesnesi)
        {
            txtMalzemeAdi.Text = mevcutMalzemeNesnesi.MalzemeAdi;
            txtMalzemeCinsi.Text = mevcutMalzemeNesnesi.MalzemeCinsi;
            txtBirim.Text = mevcutMalzemeNesnesi.Birim;
            nudFiyat.Value = mevcutMalzemeNesnesi.Fiyat;
            nudStokAdedi.Value = mevcutMalzemeNesnesi.StokAdedi;
            txtTeminFirma.Text = mevcutMalzemeNesnesi.TeminFirma;
        }

        // "Kaydet" butonuna basılınca çalışır
        // Önce doğrulama yapar, sonra SeciliMalzeme nesnesini oluşturur
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            // Malzeme adı boş bırakılamaz - zorunlu alan kontrolü
            if (string.IsNullOrWhiteSpace(txtMalzemeAdi.Text))
            {
                MessageBox.Show("Malzeme adı zorunludur.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMalzemeAdi.Focus(); // İmleci bu alana getir
                return;
            }

            // Form verilerinden yeni bir Malzeme nesnesi oluştur
            SeciliMalzeme = new Malzeme
            {
                // Düzenleme modunda ID korunur, ekleme modunda 0 (servis otomatik verir)
                Id = _mevcutMalzeme?.Id ?? 0,
                MalzemeAdi = txtMalzemeAdi.Text.Trim(),     // Trim(): başa ve sona boşlukları sil
                MalzemeCinsi = txtMalzemeCinsi.Text.Trim(),
                Birim = txtBirim.Text.Trim(),
                Fiyat = nudFiyat.Value,
                StokAdedi = (int)nudStokAdedi.Value,         // decimal'den int'e dönüştür
                TeminFirma = txtTeminFirma.Text.Trim()
            };

            // OK sonucu döndür ve formu kapat
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
