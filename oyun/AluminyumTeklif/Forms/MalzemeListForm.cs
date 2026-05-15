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
    // Malzeme listesi formu
    // Bu formda tüm malzemeleri tablo halinde görebilir, arayabilir,
    // yeni malzeme ekleyebilir, var olanı düzenleyebilir veya silebiliriz
    public class MalzemeListForm : Form
    {
        // Malzeme işlemleri için servis nesnesi
        private readonly MalzemeServisi _malzemeServisi;

        // DataGridView: verileri tablo halinde gösteren kontrol
        private DataGridView dgvMalzemeler = null!;

        // Arama kutucuğu
        private TextBox txtArama = null!;

        // Constructor: forma malzeme servisi dışarıdan verilir
        public MalzemeListForm(MalzemeServisi malzemeServisi)
        {
            _malzemeServisi = malzemeServisi;
            InitializeComponent();
            ListeYenile(); // Form açılınca listeyi doldur
        }

        // Form kontrollerini oluşturur ve yerleştirir
        private void InitializeComponent()
        {
            Text = "Malzeme Yönetimi";
            Size = new Size(900, 620);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            // --- ÜST PANEL: Arama Bölümü ---
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255),
                Padding = new Padding(10, 10, 10, 5)
            };

            var lblArama = new Label
            {
                Text = "Arama:",
                Location = new Point(10, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            // Kullanıcının arama metnini gireceği kutu
            txtArama = new TextBox
            {
                Location = new Point(65, 15),
                Size = new Size(300, 25),
                Font = new Font("Segoe UI", 9f)
            };
            // Enter tuşuna basınca da arama yapsın
            txtArama.KeyDown += (s, e) => 
            { 
                if (e.KeyCode == Keys.Enter) 
                {
                    BtnAra_Click(s, e); 
                }
            };

            var btnAra = new Button
            {
                Text = "Ara",
                Location = new Point(375, 13),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnAra.FlatAppearance.BorderSize = 0;
            btnAra.Click += BtnAra_Click;

            // Aramayı temizle ve tüm listeyi tekrar göster
            var btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(465, 13),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => { txtArama.Text = ""; ListeYenile(); };

            pnlTop.Controls.AddRange([lblArama, txtArama, btnAra, btnTemizle]);

            // --- ORTA ALAN: Malzeme Tablosu ---
            dgvMalzemeler = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,       // Sol taraftaki satır numarasını gizle
                AllowUserToAddRows = false,       // Kullanıcı satır ekleyemesin
                AllowUserToDeleteRows = false,    // Kullanıcı satır silemesez
                ReadOnly = true,                  // Hücrelere doğrudan yazılamasın
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, // Tüm satır seçilsin
                MultiSelect = false,              // Aynı anda sadece bir satır seçilebilsin
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 30 },
                Font = new Font("Segoe UI", 9f),
                GridColor = Color.FromArgb(224, 224, 224),
                // Çift satırları açık mavi göster (okunabilirlik için)
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 255) }
            };

            // Sütun başlıklarını mavi yap
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvMalzemeler.EnableHeadersVisualStyles = false; // Yukarıdaki renk ayarının çalışması için

            // Satıra çift tıklayınca düzenleme formu açılsın
            dgvMalzemeler.CellDoubleClick += DgvMalzemeler_CellDoubleClick;

            // Tablo sütunları tanımlanıyor
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", Width = 50, FillWeight = 30 });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeAdi", HeaderText = "Malzeme Adı", FillWeight = 180 });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeCinsi", HeaderText = "Malzeme Cinsi", FillWeight = 120 });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Birim", HeaderText = "Birim", FillWeight = 60 });

            // Fiyat sütunu sağa hizalı ve 2 ondalık basamaklı gösterilsin
            var fiyatCol = new DataGridViewTextBoxColumn { Name = "Fiyat", HeaderText = "Fiyat (₺)", FillWeight = 80 };
            fiyatCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            fiyatCol.DefaultCellStyle.Format = "N2"; // Örn: 1.250,00
            dgvMalzemeler.Columns.Add(fiyatCol);

            // Stok sütunu sağa hizalı
            var stokCol = new DataGridViewTextBoxColumn { Name = "StokAdedi", HeaderText = "Stok", FillWeight = 60 };
            stokCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvMalzemeler.Columns.Add(stokCol);

            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "TeminFirma", HeaderText = "Temin Firma", FillWeight = 120 });

            // --- ALT PANEL: İşlem Butonları ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255),
                Padding = new Padding(10, 10, 10, 5)
            };

            // Yeni malzeme ekleme butonu (yeşil)
            var btnYeniEkle = new Button
            {
                Text = "➕ Yeni Ekle",
                Location = new Point(10, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnYeniEkle.FlatAppearance.BorderSize = 0;
            btnYeniEkle.Click += BtnYeniEkle_Click;

            // Seçili malzemeyi düzenleme butonu (turuncu)
            var btnDuzenle = new Button
            {
                Text = "✏️ Düzenle",
                Location = new Point(130, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Click += BtnDuzenle_Click;

            // Seçili malzemeyi silme butonu (kırmızı)
            var btnSil = new Button
            {
                Text = "🗑️ Sil",
                Location = new Point(250, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            // Formu kapatma butonu (gri)
            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(370, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(96, 125, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => Close();

            pnlBottom.Controls.AddRange([btnYeniEkle, btnDuzenle, btnSil, btnKapat]);

            // Kontrolleri forma ekle
            // Not: Dock = Fill olan DataGridView en sona eklenmelidir
            Controls.Add(dgvMalzemeler);
            Controls.Add(pnlTop);
            Controls.Add(pnlBottom);
        }

        // Malzeme tablosunu günceller
        // arama parametresi null ise tüm malzemeleri, doluysa arama sonuçlarını gösterir
        private void ListeYenile(string? arama = null)
        {
            try
            {
                // Arama varsa filtreli, yoksa tüm listeyi getir
                List<Malzeme> malzemeListesi = string.IsNullOrWhiteSpace(arama)
                    ? _malzemeServisi.Listele()
                    : _malzemeServisi.Ara(arama);

                // Önce tabloyu temizle, sonra yeni verileri ekle
                dgvMalzemeler.Rows.Clear();
                // Malzemeler tabloya ekleniyor
                foreach (var gecerliMalzeme in malzemeListesi)
                {
                    dgvMalzemeler.Rows.Add(gecerliMalzeme.Id, gecerliMalzeme.MalzemeAdi, gecerliMalzeme.MalzemeCinsi, gecerliMalzeme.Birim, gecerliMalzeme.Fiyat, gecerliMalzeme.StokAdedi, gecerliMalzeme.TeminFirma);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Liste yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Ara" butonuna basılınca çalışır
        private void BtnAra_Click(object? sender, EventArgs e)
        {
            ListeYenile(txtArama.Text);
        }

        // "Yeni Ekle" butonuna basılınca yeni malzeme ekleme formu açılır
        private void BtnYeniEkle_Click(object? sender, EventArgs e)
        {
            // null geçince "yeni ekleme" modunda açılır
            var ekleFormu = new MalzemeEkleForm(null);
            if (ekleFormu.ShowDialog(this) == DialogResult.OK && ekleFormu.SeciliMalzeme != null)
            {
                try
                {
                    _malzemeServisi.Ekle(ekleFormu.SeciliMalzeme);
                    ListeYenile(txtArama.Text); // Tabloyu yenile
                    MessageBox.Show("Malzeme başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ekleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Düzenle" butonuna basılınca seçili malzemi düzenleme formunda açar
        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            // Hiçbir satır seçili değilse uyar
            if (dgvMalzemeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlenecek malzemeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AcDuzenleForm(dgvMalzemeler.SelectedRows[0]);
        }

        // Tabloda satıra çift tıklanınca düzenleme formu açılır
        private void DgvMalzemeler_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                AcDuzenleForm(dgvMalzemeler.Rows[e.RowIndex]);
            }
        }

        // Seçili satırdaki malzeme bilgisiyle düzenleme formunu açar
        private void AcDuzenleForm(DataGridViewRow row)
        {
            // Seçili satırdan ID'yi al
            int malzemeIdsi = Convert.ToInt32(row.Cells["Id"].Value);

            // O ID'li malzemeyi servisten bul
            var malzemeListesi = _malzemeServisi.Listele();
            var arananMalzeme = malzemeListesi.Find(m => m.Id == malzemeIdsi);
            if (arananMalzeme == null)
            {
                return;
            }

            // Mevcut malzemi göndererek "düzenleme" modunda aç
            var duzenleFormu = new MalzemeEkleForm(arananMalzeme);
            if (duzenleFormu.ShowDialog(this) == DialogResult.OK && duzenleFormu.SeciliMalzeme != null)
            {
                try
                {
                    _malzemeServisi.Guncelle(duzenleFormu.SeciliMalzeme);
                    ListeYenile(txtArama.Text);
                    MessageBox.Show("Malzeme başarıyla güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Güncelleme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // "Sil" butonuna basılınca seçili malzemeyi siler
        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvMalzemeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek malzemeyi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Seçili satırdan ID ve adı al
            int malzemeIdsi = Convert.ToInt32(dgvMalzemeler.SelectedRows[0].Cells["Id"].Value);
            string malzemeIsmi = dgvMalzemeler.SelectedRows[0].Cells["MalzemeAdi"].Value?.ToString() ?? "";

            // Silme işleminden önce kullanıcıya onay sor
            var onaySonucu = MessageBox.Show($"'{malzemeIsmi}' malzemesini silmek istediğinizden emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onaySonucu == DialogResult.Yes)
            {
                try
                {
                    // Servis false dönerse malzeme bir teklifte kullanılıyor demektir
                    bool silmeBasariliMi = _malzemeServisi.Sil(malzemeIdsi);
                    if (silmeBasariliMi)
                    {
                        ListeYenile(txtArama.Text);
                        MessageBox.Show("Malzeme başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Bu malzeme bir veya daha fazla teklifte kullanılmaktadır. Silinemez.",
                            "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
