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
    // Malzeme seçim formu - TeklifDetayForm tarafından açılır
    // Seçilen malzeme ve miktar bilgisi TeklifKalemi olarak döner
    public class MalzemeSecForm : Form
    {
        // Malzeme listesini çekmek için servis
        private readonly MalzemeServisi _malzemeServisi;

        // Seçilen malzemeden oluşturulan kalem nesnesi
        // TeklifDetayForm bu property'yi okur
        public TeklifKalemi? SeciliKalem { get; private set; }

        // Form kontrolleri
        private DataGridView dgvMalzemeler = null!;
        private TextBox txtArama = null!;
        private NumericUpDown nudMiktar = null!; // Kaç birim kullanılacak

        // Constructor: malzeme servisi dışarıdan verilir
        public MalzemeSecForm(MalzemeServisi malzemeServisi)
        {
            _malzemeServisi = malzemeServisi;
            InitializeComponent();
            ListeYenile(); // Formu açınca tüm malzemeleri göster
        }

        // Form bileşenlerini oluşturur
        private void InitializeComponent()
        {
            Text = "Malzeme Seç";
            Size = new Size(780, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog; // Boyut değiştirilemez
            MaximizeBox = false;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            // --- ÜST BAŞLIK PANELİ ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            var lblBaslik = new Label
            {
                Text = "Malzeme Seç",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblBaslik);

            // --- ARAMA PANELİ ---
            var pnlArama = new Panel
            {
                Dock = DockStyle.Top,
                Height = 45,
                BackColor = Color.FromArgb(245, 248, 255),
                Padding = new Padding(10, 8, 10, 5)
            };

            var lblArama = new Label
            {
                Text = "Arama:",
                Location = new Point(10, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            txtArama = new TextBox
            {
                Location = new Point(65, 10),
                Size = new Size(250, 25),
                Font = new Font("Segoe UI", 9f)
            };
            // Yazarken anlık arama yapsın (her harf girilince filtreler)
            txtArama.TextChanged += (s, e) => ListeYenile(txtArama.Text);

            pnlArama.Controls.AddRange([lblArama, txtArama]);

            // --- MALZEME TABLOSU ---
            dgvMalzemeler = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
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
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 255) }
            };
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 150, 243);
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMalzemeler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvMalzemeler.EnableHeadersVisualStyles = false;

            // Satıra çift tıklayınca da seçim yapılsın (kullanıcı kolaylığı)
            dgvMalzemeler.CellDoubleClick += (s, e) => 
            { 
                if (e.RowIndex >= 0) 
                {
                    BtnSec_Click(s, e); 
                }
            };

            // ID sütununu gizliyoruz (arka planda kullanılır ama gösterilmez)
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id", HeaderText = "ID", FillWeight = 30, Visible = false });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeAdi", HeaderText = "Malzeme Adı", FillWeight = 200 });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "MalzemeCinsi", HeaderText = "Cinsi", FillWeight = 120 });
            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "Birim", HeaderText = "Birim", FillWeight = 60 });

            var fiyatCol = new DataGridViewTextBoxColumn { Name = "Fiyat", HeaderText = "Fiyat (₺)", FillWeight = 80 };
            fiyatCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            fiyatCol.DefaultCellStyle.Format = "N2";
            dgvMalzemeler.Columns.Add(fiyatCol);

            dgvMalzemeler.Columns.Add(new DataGridViewTextBoxColumn { Name = "StokAdedi", HeaderText = "Stok", FillWeight = 60 });

            // --- ALT PANEL: Miktar ve Butonlar ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 60,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            var lblMiktar = new Label
            {
                Text = "Miktar:",
                Location = new Point(10, 20),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            // Miktar girişi: kaç birim kullanılacak (en az 1, en fazla 99999)
            nudMiktar = new NumericUpDown
            {
                Location = new Point(70, 17),
                Size = new Size(90, 25),
                Minimum = 1,
                Maximum = 99999,
                Value = 1, // Varsayılan: 1
                Font = new Font("Segoe UI", 9f)
            };

            // Seç butonu (yeşil) - seçili malzemeyi kabul eder
            var btnSec = new Button
            {
                Text = "✔ Seç",
                Location = new Point(540, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnSec.FlatAppearance.BorderSize = 0;
            btnSec.Click += BtnSec_Click;

            // İptal butonu (gri) - hiçbir şey seçmeden formu kapatır
            var btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(650, 15),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnIptal.FlatAppearance.BorderSize = 0;
            btnIptal.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            pnlBottom.Controls.AddRange([lblMiktar, nudMiktar, btnSec, btnIptal]);

            // Kontrolleri forma ekle (Dock sırası önemli)
            Controls.Add(dgvMalzemeler);
            Controls.Add(pnlArama);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBottom);
        }

        // Malzeme tablosunu günceller
        // arama metni boşsa tümünü, doluysa filtrelenmiş listeyi gösterir
        private void ListeYenile(string? arama = null)
        {
            try
            {
                List<Malzeme> malzemeListesi = string.IsNullOrWhiteSpace(arama)
                    ? _malzemeServisi.Listele()
                    : _malzemeServisi.Ara(arama);

                dgvMalzemeler.Rows.Clear();
                // Malzemeler tabloya ekleniyor
                foreach (var gecerliMalzeme in malzemeListesi)
                {
                    dgvMalzemeler.Rows.Add(gecerliMalzeme.Id, gecerliMalzeme.MalzemeAdi, gecerliMalzeme.MalzemeCinsi, gecerliMalzeme.Birim, gecerliMalzeme.Fiyat, gecerliMalzeme.StokAdedi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Liste yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // "Seç" butonuna basılınca seçili malzemeden TeklifKalemi oluşturur
        private void BtnSec_Click(object? sender, EventArgs e)
        {
            if (dgvMalzemeler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen bir malzeme seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Seçili satırdan malzeme bilgilerini al
            var seciliSatir = dgvMalzemeler.SelectedRows[0];
            int malzemeIdsi = Convert.ToInt32(seciliSatir.Cells["Id"].Value);
            string malzemeAdi = seciliSatir.Cells["MalzemeAdi"].Value?.ToString() ?? "";
            string malzemeBirimi = seciliSatir.Cells["Birim"].Value?.ToString() ?? "";
            decimal malzemeFiyati = Convert.ToDecimal(seciliSatir.Cells["Fiyat"].Value);
            int kullanimMiktari = (int)nudMiktar.Value;

            // TeklifKalemi nesnesi oluştur ve dışarıya aktar
            SeciliKalem = new TeklifKalemi
            {
                MalzemeId = malzemeIdsi,
                MalzemeAdi = malzemeAdi,
                Birim = malzemeBirimi,
                BirimFiyat = malzemeFiyati,  // Anındaki fiyatı kopyala (malzeme fiyatı değişse bile teklif etkilenmez)
                Miktar = kullanimMiktari
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
