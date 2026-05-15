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
using AluminyumTeklif.Services;

namespace AluminyumTeklif.Forms
{
    // Teklif detay formu
    // Yeni teklif oluşturmak veya var olan teklifi düzenlemek için kullanılır
    public class TeklifDetayForm : Form
    {
        // Düzenleme modunda mevcut teklif bilgisi
        private readonly Teklif? _mevcutTeklif;
        private readonly TeklifServisi _teklifServisi;
        private readonly MalzemeServisi _malzemeServisi;

        // Mod belirleme: mevcut teklif varsa düzenleme, yoksa yeni oluşturma
        private readonly bool _editMode;

        // Form kontrolleri
        private TextBox txtFirmaAdi = null!;
        private TextBox txtProjeAdi = null!;
        private DateTimePicker dtpTarih = null!;  // Tarih seçici
        private Label lblTeklifNo = null!;
        private DataGridView dgvKalemler = null!;  // Malzeme kalemleri tablosu
        private Label lblToplamFiyat = null!;      // Hesaplanan toplam

        // Teklif kalemlerini geçici olarak burada tutuyoruz
        // Kaydet'e basılınca teklif nesnesine aktarılır
        // readonly: constructor dışında yeniden atanamaz
        private readonly List<TeklifKalemi> _kalemler = [];

        // Constructor: teklif null ise yeni, değilse düzenleme modu
        public TeklifDetayForm(Teklif? teklif, TeklifServisi teklifServisi, MalzemeServisi malzemeServisi)
        {
            _mevcutTeklif = teklif;
            _teklifServisi = teklifServisi;
            _malzemeServisi = malzemeServisi;
            _editMode = teklif != null;

            // Düzenleme modunda mevcut kalemleri kopyala
            // Kopyalamak önemli: direkt referans verirsek orijinal değişir
            // [.. liste] sözdizimi: listeyi spread operatörüyle yeni koleksiyona kopyalar
            if (_mevcutTeklif?.Kalemler != null)
            {
                _kalemler = [.. _mevcutTeklif.Kalemler];
            }

            InitializeComponent();

            // Düzenleme modunda mevcut bilgileri forma yükle
            if (_mevcutTeklif != null)
            {
                FormDoldur(_mevcutTeklif);
            }

            KalemlerYenile(); // Malzeme tablosunu doldur
        }

        // Tüm form bileşenlerini oluşturur
        private void InitializeComponent()
        {
            Text = _editMode ? "Teklif Düzenle" : "Yeni Teklif";
            Size = new Size(860, 680);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;
            MinimumSize = new Size(860, 680); // En küçük pencere boyutu

            // --- ÜST BAŞLIK PANELİ ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(76, 175, 80) // Yeşil tema
            };
            var lblBaslik = new Label
            {
                Text = _editMode ? "Teklif Düzenle" : "Yeni Teklif Oluştur",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblBaslik);

            // --- TEKLİF BİLGİLERİ GRUBU ---
            // GroupBox: ilgili kontrolleri bir çerçeve içinde gruplayan kontrol
            var grpBilgiler = new GroupBox
            {
                Text = "Teklif Bilgileri",
                Location = new Point(10, 58),
                Size = new Size(820, 120),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            var lblTeklifNoLbl = new Label
            {
                Text = "Teklif No:",
                Location = new Point(15, 28),
                Size = new Size(90, 22),
                TextAlign = ContentAlignment.MiddleRight
            };

            // Teklif No: yeni oluşturmada otomatik, düzenlemede mevcut numarayı göster
            lblTeklifNo = new Label
            {
                Text = _editMode ? _mevcutTeklif!.TeklifNo.ToString() : "(Otomatik)",
                Location = new Point(115, 28),
                Size = new Size(120, 22),
                Font = new Font("Segoe UI", 9f, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            var lblFirma = new Label
            {
                Text = "Firma Adı: *",  // * zorunlu alan
                Location = new Point(15, 60),
                Size = new Size(90, 22),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtFirmaAdi = new TextBox
            {
                Location = new Point(115, 58),
                Size = new Size(260, 25),
                Font = new Font("Segoe UI", 9f)
            };

            var lblProje = new Label
            {
                Text = "Proje Adı:",
                Location = new Point(400, 60),
                Size = new Size(90, 22),
                TextAlign = ContentAlignment.MiddleRight
            };
            txtProjeAdi = new TextBox
            {
                Location = new Point(500, 58),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 9f)
            };

            var lblTarih = new Label
            {
                Text = "Tarih:",
                Location = new Point(245, 28),
                Size = new Size(60, 22),
                TextAlign = ContentAlignment.MiddleRight
            };

            // DateTimePicker: takvimden tarih seçmeyi sağlar
            dtpTarih = new DateTimePicker
            {
                Location = new Point(315, 26),
                Size = new Size(200, 25),
                Format = DateTimePickerFormat.Short, // Kısa format: 25.12.2024
                Font = new Font("Segoe UI", 9f),
                Value = DateTime.Now
            };

            grpBilgiler.Controls.AddRange([lblTeklifNoLbl, lblTeklifNo, lblFirma, txtFirmaAdi,
                lblProje, txtProjeAdi, lblTarih, dtpTarih]);

            // --- MALZEMELER GRUBU ---
            var grpMalzemeler = new GroupBox
            {
                Text = "Malzemeler",
                Location = new Point(10, 185),
                Size = new Size(820, 360),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                // Anchor: form yeniden boyutlandırılırsa bu kontrol de büyüsün
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            // Teklif kalemleri tablosu
            dgvKalemler = new DataGridView
            {
                Location = new Point(10, 22),
                Size = new Size(800, 285),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 34,
                RowTemplate = { Height = 28 },
                Font = new Font("Segoe UI", 9f),
                GridColor = Color.FromArgb(224, 224, 224),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 255) },
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };
            dgvKalemler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(76, 175, 80);
            dgvKalemler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKalemler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvKalemler.EnableHeadersVisualStyles = false;

            // Kalem tablosu sütunları
            dgvKalemler.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeAdi", HeaderText = "Malzeme Adı", FillWeight = 220 });
            dgvKalemler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Birim", HeaderText = "Birim", FillWeight = 70 });

            var birimFiyatCol = new DataGridViewTextBoxColumn { Name = "BirimFiyat", HeaderText = "Birim Fiyat (₺)", FillWeight = 110 };
            birimFiyatCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            birimFiyatCol.DefaultCellStyle.Format = "N2";
            dgvKalemler.Columns.Add(birimFiyatCol);

            var miktarCol = new DataGridViewTextBoxColumn { Name = "Miktar", HeaderText = "Miktar", FillWeight = 80 };
            miktarCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvKalemler.Columns.Add(miktarCol);

            var toplamCol = new DataGridViewTextBoxColumn { Name = "ToplamFiyat", HeaderText = "Toplam (₺)", FillWeight = 110 };
            toplamCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            toplamCol.DefaultCellStyle.Format = "N2";
            dgvKalemler.Columns.Add(toplamCol);

            // Malzeme Ekle butonu: malzeme listesinden seçim yapılır
            var btnMalzemeEkle = new Button
            {
                Text = "➕ Malzeme Ekle",
                Location = new Point(10, 315),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnMalzemeEkle.FlatAppearance.BorderSize = 0;
            btnMalzemeEkle.Click += BtnMalzemeEkle_Click;

            // Malzeme Çıkar butonu: seçili kalemi listeden siler
            var btnMalzemeCikar = new Button
            {
                Text = "➖ Malzeme Çıkar",
                Location = new Point(160, 315),
                Size = new Size(140, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            };
            btnMalzemeCikar.FlatAppearance.BorderSize = 0;
            btnMalzemeCikar.Click += BtnMalzemeCikar_Click;

            grpMalzemeler.Controls.AddRange([dgvKalemler, btnMalzemeEkle, btnMalzemeCikar]);

            // --- ALT PANEL: Toplam Fiyat ve Butonlar ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            // Toplam fiyat etiketi - malzeme eklenip çıkarıldıkça güncellenir
            lblToplamFiyat = new Label
            {
                Text = "Toplam Fiyat: ₺0,00",
                Location = new Point(15, 18),
                Size = new Size(350, 28),
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(76, 175, 80)
            };

            var btnKaydet = new Button
            {
                Text = "💾 Kaydet",
                Location = new Point(600, 15),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.Click += BtnKaydet_Click;

            var btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(720, 15),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlBottom.Controls.AddRange([lblToplamFiyat, btnKaydet, btnIptal]);

            // Forma ekle (sıra önemli: header en üste gelir)
            Controls.Add(grpBilgiler);
            Controls.Add(grpMalzemeler);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBottom);
        }

        // Düzenleme modunda mevcut teklif bilgilerini forma yükler
        private void FormDoldur(Teklif mevcutTeklifNesnesi)
        {
            txtFirmaAdi.Text = mevcutTeklifNesnesi.FirmaAdi;
            txtProjeAdi.Text = mevcutTeklifNesnesi.ProjeAdi;
            dtpTarih.Value = mevcutTeklifNesnesi.OlusturmaTarihi;
        }

        // Kalem tablosunu ve toplam fiyatı günceller
        // Malzeme eklenince veya çıkarılınca bu metot çağrılır
        private void KalemlerYenile()
        {
            dgvKalemler.Rows.Clear();
            decimal genelToplam = 0;

            // Kalemler taranarak toplam fiyat hesaplanıyor
            foreach (var gecerliKalem in _kalemler)
            {
                dgvKalemler.Rows.Add(gecerliKalem.MalzemeAdi, gecerliKalem.Birim, gecerliKalem.BirimFiyat, gecerliKalem.Miktar, gecerliKalem.ToplamFiyat);
                genelToplam += gecerliKalem.ToplamFiyat; // Her kalemin toplamını ekle
            }

            // Toplam etiketi güncelle (N2 formatı: 1.250,00)
            lblToplamFiyat.Text = $"Toplam Fiyat: ₺{genelToplam:N2}";
        }

        // "Malzeme Ekle" butonuna basılınca malzeme seçim penceresi açılır
        private void BtnMalzemeEkle_Click(object? sender, EventArgs e)
        {
            var secimFormu = new MalzemeSecForm(_malzemeServisi);
            if (secimFormu.ShowDialog(this) == DialogResult.OK && secimFormu.SeciliKalem != null)
            {
                // Aynı malzeme zaten listede var mı kontrol ediliyor
                var varOlanKalem = _kalemler.Find(k => k.MalzemeId == secimFormu.SeciliKalem.MalzemeId);
                if (varOlanKalem != null)
                {
                    // Varsa miktarı artırma seçeneği sunuluyor
                    var onaySonucu = MessageBox.Show(
                        $"'{secimFormu.SeciliKalem.MalzemeAdi}' zaten listede var. Miktarı güncellemek ister misiniz?",
                        "Malzeme Mevcut", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (onaySonucu == DialogResult.Yes)
                    {
                        varOlanKalem.Miktar += secimFormu.SeciliKalem.Miktar; // Miktarı üstüne ekle
                        KalemlerYenile();
                    }
                }
                else
                {
                    // Yeni kalem olarak ekleniyor
                    _kalemler.Add(secimFormu.SeciliKalem);
                    KalemlerYenile();
                }
            }
        }

        // "Malzeme Çıkar" butonuna basılınca seçili kalemi listeden siler
        private void BtnMalzemeCikar_Click(object? sender, EventArgs e)
        {
            if (dgvKalemler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen çıkarılacak kalemi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Tablodaki satır indeksi = _kalemler listesindeki indeks
            int seciliIndeks = dgvKalemler.SelectedRows[0].Index;
            if (seciliIndeks >= 0 && seciliIndeks < _kalemler.Count)
            {
                string kalemAdi = _kalemler[seciliIndeks].MalzemeAdi;
                var onaySonucu = MessageBox.Show($"'{kalemAdi}' listeden çıkarılsın mı?", "Onay",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (onaySonucu == DialogResult.Yes)
                {
                    _kalemler.RemoveAt(seciliIndeks);
                    KalemlerYenile(); // Tabloyu ve toplamı güncelle
                }
            }
        }

        // "Kaydet" butonuna basılınca doğrulama yapar ve teklifi kaydeder
        private void BtnKaydet_Click(object? sender, EventArgs e)
        {
            // Firma adı zorunlu alan kontrolü
            if (string.IsNullOrWhiteSpace(txtFirmaAdi.Text))
            {
                MessageBox.Show("Firma adı zorunludur.", "Doğrulama Hatası", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirmaAdi.Focus();
                return;
            }

            // Malzeme eklenmeden de kaydedilebilir ama kullanıcıya sor
            if (_kalemler.Count == 0)
            {
                var kullaniciCevabi = MessageBox.Show("Teklif kalemler içermiyor. Yine de kaydetmek istiyor musunuz?",
                    "Uyarı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (kullaniciCevabi != DialogResult.Yes)
                {
                    return;
                }
            }

            try
            {
                // Form verilerinden Teklif nesnesi oluştur
                var yeniKayitTeklifi = new Teklif
                {
                    // Düzenleme modunda eski TeklifNo korunur, yenide 0 (servis otomatik verir)
                    TeklifNo = _mevcutTeklif?.TeklifNo ?? 0,
                    FirmaAdi = txtFirmaAdi.Text.Trim(),
                    ProjeAdi = txtProjeAdi.Text.Trim(),
                    OlusturmaTarihi = dtpTarih.Value,
                    Kalemler = _kalemler
                };

                if (_editMode)
                {
                    _teklifServisi.Guncelle(yeniKayitTeklifi);
                    MessageBox.Show("Teklif başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    _teklifServisi.Ekle(yeniKayitTeklifi);
                    MessageBox.Show("Teklif başarıyla oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Kaydetme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
