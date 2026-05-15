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
    // Teklif listesi ve yönetim formu
    public class TeklifListForm : Form
    {
        // Teklif ve malzeme servislerine ihtiyaç var
        private readonly TeklifServisi _teklifServisi;
        private readonly MalzemeServisi _malzemeServisi;

        // Teklif tablosu
        private DataGridView dgvTeklifler = null!;

        // Arama kutuları: firma adı ve proje adı için ayrı ayrı
        private TextBox txtFirmaAdi = null!;
        private TextBox txtProjeAdi = null!;

        // Constructor: her iki servisi de dışarıdan alır
        public TeklifListForm(TeklifServisi teklifServisi, MalzemeServisi malzemeServisi)
        {
            _teklifServisi = teklifServisi;
            _malzemeServisi = malzemeServisi;
            InitializeComponent();
            ListeYenile(); // Form açılınca teklifleri yükle
        }

        // Form bileşenlerini oluşturur
        private void InitializeComponent()
        {
            Text = "Teklif Yönetimi";
            Size = new Size(950, 640);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            // --- ÜST PANEL: Arama Bölümü ---
            // İki arama kutusu var: biri firmaya, diğeri projeye göre arar
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255),
                Padding = new Padding(10, 10, 10, 5)
            };

            var lblFirma = new Label
            {
                Text = "Firma:",
                Location = new Point(10, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            // Firma adına göre arama kutusu
            txtFirmaAdi = new TextBox
            {
                Location = new Point(55, 15),
                Size = new Size(180, 25),
                Font = new Font("Segoe UI", 9f)
            };

            var lblProje = new Label
            {
                Text = "Proje:",
                Location = new Point(245, 18),
                AutoSize = true,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };

            // Proje adına göre arama kutusu
            txtProjeAdi = new TextBox
            {
                Location = new Point(290, 15),
                Size = new Size(180, 25),
                Font = new Font("Segoe UI", 9f)
            };

            var btnAra = new Button
            {
                Text = "Ara",
                Location = new Point(480, 13),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnAra.FlatAppearance.BorderSize = 0;
            btnAra.Click += BtnAra_Click;

            // Her iki arama kutusunu da temizler ve tüm listeyi gösterir
            var btnTemizle = new Button
            {
                Text = "Temizle",
                Location = new Point(570, 13),
                Size = new Size(80, 28),
                BackColor = Color.FromArgb(158, 158, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.Click += (s, e) => { txtFirmaAdi.Text = ""; txtProjeAdi.Text = ""; ListeYenile(); };

            pnlTop.Controls.AddRange([lblFirma, txtFirmaAdi, lblProje, txtProjeAdi, btnAra, btnTemizle]);

            // --- ORTA ALAN: Teklif Tablosu ---
            dgvTeklifler = new DataGridView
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
                ColumnHeadersHeight = 36,
                RowTemplate = { Height = 30 },
                Font = new Font("Segoe UI", 9f),
                GridColor = Color.FromArgb(224, 224, 224),
                AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(248, 250, 255) }
            };

            // Başlık satırını yeşil yap (teklif formu yeşil temalı)
            dgvTeklifler.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(76, 175, 80);
            dgvTeklifler.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvTeklifler.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgvTeklifler.EnableHeadersVisualStyles = false;

            // Çift tıklayınca düzenleme formu açılsın
            dgvTeklifler.CellDoubleClick += DgvTeklifler_CellDoubleClick;

            // Tablo sütunları
            dgvTeklifler.Columns.Add(new DataGridViewTextBoxColumn { Name = "TeklifNo", HeaderText = "Teklif No", FillWeight = 60 });
            dgvTeklifler.Columns.Add(new DataGridViewTextBoxColumn { Name = "FirmaAdi", HeaderText = "Firma Adı", FillWeight = 200 });
            dgvTeklifler.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProjeAdi", HeaderText = "Proje Adı", FillWeight = 200 });
            dgvTeklifler.Columns.Add(new DataGridViewTextBoxColumn { Name = "OlusturmaTarihi", HeaderText = "Tarih", FillWeight = 100 });

            // Toplam fiyat sağa hizalı ve para formatında
            var fiyatCol = new DataGridViewTextBoxColumn { Name = "ToplamFiyat", HeaderText = "Toplam (₺)", FillWeight = 100 };
            fiyatCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            fiyatCol.DefaultCellStyle.Format = "N2";
            dgvTeklifler.Columns.Add(fiyatCol);

            // --- ALT PANEL: İşlem Butonları ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255),
                Padding = new Padding(10, 10, 10, 5)
            };

            // Yeni teklif oluşturma butonu (yeşil)
            var btnYeni = new Button
            {
                Text = "➕ Yeni Teklif",
                Location = new Point(10, 13),
                Size = new Size(120, 30),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnYeni.FlatAppearance.BorderSize = 0;
            btnYeni.Click += BtnYeni_Click;

            // Seçili teklifi düzenleme butonu (turuncu)
            var btnDuzenle = new Button
            {
                Text = "✏️ Düzenle",
                Location = new Point(140, 13),
                Size = new Size(110, 30),
                BackColor = Color.FromArgb(255, 152, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnDuzenle.FlatAppearance.BorderSize = 0;
            btnDuzenle.Click += BtnDuzenle_Click;

            // Seçili teklifi silme butonu (kırmızı)
            var btnSil = new Button
            {
                Text = "🗑️ Sil",
                Location = new Point(260, 13),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(244, 67, 54),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.Click += BtnSil_Click;

            // Seçili teklifin raporunu gösteren butonu (mavi)
            var btnRapor = new Button
            {
                Text = "📄 Rapor",
                Location = new Point(370, 13),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnRapor.FlatAppearance.BorderSize = 0;
            btnRapor.Click += BtnRapor_Click;

            // Formu kapatma butonu (gri)
            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(480, 13),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(96, 125, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => Close();

            pnlBottom.Controls.AddRange([btnYeni, btnDuzenle, btnSil, btnRapor, btnKapat]);

            Controls.Add(dgvTeklifler);
            Controls.Add(pnlTop);
            Controls.Add(pnlBottom);
        }

        // Teklif tablosunu günceller
        // firma ve proje boşsa tüm liste, doluysa filtrelenmiş liste gelir
        private void ListeYenile(string? firma = null, string? proje = null)
        {
            try
            {
                List<Teklif> teklifListesi = (string.IsNullOrWhiteSpace(firma) && string.IsNullOrWhiteSpace(proje))
                    ? _teklifServisi.Listele()
                    : _teklifServisi.Ara(firma ?? "", proje ?? "");

                dgvTeklifler.Rows.Clear();
                // Teklifler tabloya ekleniyor
                foreach (var gecerliTeklif in teklifListesi)
                {
                    dgvTeklifler.Rows.Add(
                        gecerliTeklif.TeklifNo,
                        gecerliTeklif.FirmaAdi,
                        gecerliTeklif.ProjeAdi,
                        gecerliTeklif.OlusturmaTarihi.ToString("dd.MM.yyyy"), // Tarih formatı: 25.12.2024
                        gecerliTeklif.ToplamFiyat
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Liste yüklenirken hata: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Arama butonuna basılınca her iki arama kutusunu kullanarak filtrele
        private void BtnAra_Click(object? sender, EventArgs e)
        {
            ListeYenile(txtFirmaAdi.Text, txtProjeAdi.Text);
        }

        // Yeni teklif oluşturma butonuna basılınca boş detay formu açılır
        private void BtnYeni_Click(object? sender, EventArgs e)
        {
            // null geçiyoruz: "yeni oluşturma" modu
            var detayFormu = new TeklifDetayForm(null, _teklifServisi, _malzemeServisi);
            if (detayFormu.ShowDialog(this) == DialogResult.OK)
            {
                ListeYenile(txtFirmaAdi.Text, txtProjeAdi.Text); // Listeyi güncelle
            }
        }

        // Düzenle butonuna basılınca seçili teklifi düzenleme formunda açar
        private void BtnDuzenle_Click(object? sender, EventArgs e)
        {
            if (dgvTeklifler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen düzenlenecek teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            AcDuzenleForm(dgvTeklifler.SelectedRows[0]);
        }

        // Tabloda satıra çift tıklanınca düzenleme formu açılır
        private void DgvTeklifler_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                AcDuzenleForm(dgvTeklifler.Rows[e.RowIndex]);
            }
        }

        // Seçili satırdan teklifi bulur ve düzenleme formunu açar
        private void AcDuzenleForm(DataGridViewRow row)
        {
            int teklifNumarasi = Convert.ToInt32(row.Cells["TeklifNo"].Value);
            var teklifListesi = _teklifServisi.Listele();
            var teklifNesnesi = teklifListesi.Find(t => t.TeklifNo == teklifNumarasi);
            if (teklifNesnesi == null)
            {
                return;
            }

            var detayFormu = new TeklifDetayForm(teklifNesnesi, _teklifServisi, _malzemeServisi);
            if (detayFormu.ShowDialog(this) == DialogResult.OK)
            {
                ListeYenile(txtFirmaAdi.Text, txtProjeAdi.Text);
            }
        }

        // Silme butonuna basılınca onay alarak siler
        private void BtnSil_Click(object? sender, EventArgs e)
        {
            if (dgvTeklifler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silinecek teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int teklifNumarasi = Convert.ToInt32(dgvTeklifler.SelectedRows[0].Cells["TeklifNo"].Value);
            string firmaIsmi = dgvTeklifler.SelectedRows[0].Cells["FirmaAdi"].Value?.ToString() ?? "";

            // Kullanıcıya onay sorusu sor
            var onaySonucu = MessageBox.Show($"Teklif No {teklifNumarasi} ({firmaIsmi}) silinsin mi?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onaySonucu == DialogResult.Yes)
            {
                try
                {
                    _teklifServisi.Sil(teklifNumarasi);
                    ListeYenile(txtFirmaAdi.Text, txtProjeAdi.Text);
                    MessageBox.Show("Teklif silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Silme hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Rapor butonuna basılınca seçili teklif için rapor formu açılır
        private void BtnRapor_Click(object? sender, EventArgs e)
        {
            if (dgvTeklifler.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen rapor oluşturulacak teklifi seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int teklifNumarasi = Convert.ToInt32(dgvTeklifler.SelectedRows[0].Cells["TeklifNo"].Value);
            var teklifListesi = _teklifServisi.Listele();
            var teklifNesnesi = teklifListesi.Find(t => t.TeklifNo == teklifNumarasi);
            if (teklifNesnesi == null)
            {
                return;
            }

            // Teklif nesnesini rapor formuna gönder
            var raporFormu = new RaporForm(teklifNesnesi);
            raporFormu.ShowDialog(this);
        }
    }
}
