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

using System.Drawing.Printing; // Yazdırma işlemleri için
using System.Text;             // StringBuilder için
using AluminyumTeklif.Models;

namespace AluminyumTeklif.Forms
{
    // Teklif raporu formu
    // Teklif bilgilerini düzenli bir metin raporu olarak gösterir
    public class RaporForm : Form
    {
        // Raporu oluşturmak için teklif nesnesini saklarız
        private readonly Teklif _teklif;

        // RichTextBox: biçimlendirilmiş metin gösterme kontrolü
        private RichTextBox rtbRapor = null!;

        // Constructor: rapor hangi teklife aitse o teklif verilir
        public RaporForm(Teklif teklif)
        {
            _teklif = teklif;
            InitializeComponent();
            RaporOlustur(); // Formu açınca raporu hazırla
        }

        // Form bileşenlerini oluşturur
        private void InitializeComponent()
        {
            // Başlık çubuğunda teklif numarası göster
            Text = $"Teklif Raporu - No: {_teklif.TeklifNo}";
            Size = new Size(750, 680);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9f);
            BackColor = Color.White;

            // --- ÜST BAŞLIK PANELİ ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 48,
                BackColor = Color.FromArgb(33, 150, 243)
            };
            var lblBaslik = new Label
            {
                Text = $"Teklif Raporu - No: {_teklif.TeklifNo}",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlHeader.Controls.Add(lblBaslik);

            // --- RAPOR METİN ALANI ---
            // Courier New: sabit genişlikli yazı tipi (tabloların düzgün görünmesi için)
            rtbRapor = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,         // Kullanıcı düzenleyemesin
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Courier New", 10f), // Monospace font - sütunlar hizalanır
                ScrollBars = RichTextBoxScrollBars.Vertical,
                Padding = new Padding(15)
            };

            // --- ALT PANEL: Yazdır ve Kapat Butonları ---
            var pnlBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 55,
                BackColor = Color.FromArgb(245, 248, 255)
            };

            // Yazdır butonu (mavi) - raporu yazıcıya gönderir
            var btnYazdir = new Button
            {
                Text = "🖨️ Yazdır",
                Location = new Point(530, 13),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnYazdir.FlatAppearance.BorderSize = 0;
            btnYazdir.Click += BtnYazdir_Click;

            // Kapat butonu (gri) - formu kapatır
            var btnKapat = new Button
            {
                Text = "Kapat",
                Location = new Point(640, 13),
                Size = new Size(100, 30),
                BackColor = Color.FromArgb(96, 125, 139),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
            btnKapat.FlatAppearance.BorderSize = 0;
            btnKapat.Click += (s, e) => Close();

            pnlBottom.Controls.AddRange([btnYazdir, btnKapat]);

            Controls.Add(rtbRapor);
            Controls.Add(pnlHeader);
            Controls.Add(pnlBottom);
        }

        // Teklif bilgilerinden biçimlendirilmiş rapor metni oluşturur
        private void RaporOlustur()
        {
            // StringBuilder: metin parçalarını birleştirip uzun string oluşturmak için
            // String + String yazmak yerine StringBuilder daha verimlidir
            var metinOlusturucu = new StringBuilder();

            // Ayraç çizgileri - target-typed new: tür zaten string olduğu için tekrar yazmaya gerek yok
            string ayracCizgisi = new('=', 72); // 72 tane = karakteri
            string satirAyraci = new('-', 72);   // 72 tane - karakteri

            // Üst başlık
            metinOlusturucu.AppendLine(ayracCizgisi);
            metinOlusturucu.AppendLine("         ALÜMINYUM DOĞRAMA ATÖLYESİ");
            metinOlusturucu.AppendLine("             TEKLİF FORMU");
            metinOlusturucu.AppendLine(ayracCizgisi);
            metinOlusturucu.AppendLine();

            // Teklif genel bilgileri
            metinOlusturucu.AppendLine($"  Teklif No    : {_teklif.TeklifNo}");
            metinOlusturucu.AppendLine($"  Firma Adı    : {_teklif.FirmaAdi}");
            metinOlusturucu.AppendLine($"  Proje Adı    : {_teklif.ProjeAdi}");
            metinOlusturucu.AppendLine($"  Tarih        : {_teklif.OlusturmaTarihi:dd MMMM yyyy}"); // Örn: 25 Aralık 2024
            metinOlusturucu.AppendLine();

            // Malzeme tablosu başlık satırı
            // Sütun genişlikleri: -28 sola hizalı 28 karakter, 12 sağa hizalı 12 karakter
            metinOlusturucu.AppendLine(satirAyraci);
            metinOlusturucu.AppendLine($"  {"MALZEME ADI",-28} {"BİRİM",-8} {"B.FİYAT",12} {"MİKTAR",7} {"TOPLAM",12}");
            metinOlusturucu.AppendLine(satirAyraci);

            // Teklif kalemleri listeleniyor
            if (_teklif.Kalemler != null)
            {
                int siraNumarasi = 1; // Sıra numarası
                foreach (var teklifKalemi in _teklif.Kalemler)
                {
                    // Uzun malzeme adlarını kırp (..) ile göster
                    // AsSpan + Concat: Substring + "+" yerine daha verimli birleştirme
                    string malzemeKisaAdi = teklifKalemi.MalzemeAdi.Length > 26
                        ? string.Concat(teklifKalemi.MalzemeAdi.AsSpan(0, 26), "..")
                        : teklifKalemi.MalzemeAdi;

                    metinOlusturucu.AppendLine($"  {siraNumarasi,2}. {malzemeKisaAdi,-26} {teklifKalemi.Birim,-8} {teklifKalemi.BirimFiyat,10:N2}₺ {teklifKalemi.Miktar,6} {teklifKalemi.ToplamFiyat,10:N2}₺");
                    siraNumarasi++;
                }
            }

            // Genel toplam ve dipnot
            metinOlusturucu.AppendLine(satirAyraci);
            metinOlusturucu.AppendLine($"  {"GENEL TOPLAM:",-50} {_teklif.ToplamFiyat,10:N2}₺");
            metinOlusturucu.AppendLine(ayracCizgisi);
            metinOlusturucu.AppendLine();
            metinOlusturucu.AppendLine("  Not: Bu teklif bilgilendirme amaçlıdır. KDV dahil değildir.");
            metinOlusturucu.AppendLine();
            metinOlusturucu.AppendLine($"  Oluşturulma Tarihi: {DateTime.Now:dd.MM.yyyy HH:mm}");
            metinOlusturucu.AppendLine(ayracCizgisi);

            // StringBuilder'dan oluşturulan metni RichTextBox'a aktar
            rtbRapor.Text = metinOlusturucu.ToString();
        }

        // "Yazdır" butonuna basılınca raporu yazıcıya gönderir
        private void BtnYazdir_Click(object? sender, EventArgs e)
        {
            try
            {
                // PrintDocument: yazıcıya göndermek için kullanılan sınıf
                var yaziciBelgesi = new PrintDocument
                {
                    DocumentName = $"Teklif_{_teklif.TeklifNo}_{_teklif.FirmaAdi}"
                };

                string tumRaporMetni = rtbRapor.Text;
                int karakterIndeksi = 0; // Hangi karakterden itibaren yazdırıldığını takip eder

                // Her sayfa için çağrılır (rapor birden fazla sayfaya sığabilir)
                yaziciBelgesi.PrintPage += (ps, pe) =>
                {
                    var cizimNesnesi = pe.Graphics!;
                    var yaziTipi = new Font("Courier New", 10f);
                    var fircaRengi = Brushes.Black;
                    float satirYuksekligi = yaziTipi.GetHeight(cizimNesnesi); // Bir satırın piksel yüksekliği
                    float yKoordinati = pe.MarginBounds.Top;        // Sayfanın üst kenar boşluğu
                    float solKenarBoshlugu = pe.MarginBounds.Left;
                    float maksimumYKoordinati = pe.MarginBounds.Bottom;  // Sayfanın alt sınırı

                    // Sayfa dolana kadar satır satır yazdırılıyor
                    while (karakterIndeksi < tumRaporMetni.Length && yKoordinati + satirYuksekligi <= maksimumYKoordinati)
                    {
                        // Bir sonraki satır sonunu bul
                        int satirSonuIndeksi = tumRaporMetni.IndexOf('\n', karakterIndeksi);
                        string satirMetni;

                        if (satirSonuIndeksi < 0)
                        {
                            // Son satır (sonda \n yok) - [karakterIndeksi..] range: karakterIndeksi'ten sona kadar
                            satirMetni = tumRaporMetni[karakterIndeksi..];
                            karakterIndeksi = tumRaporMetni.Length;
                        }
                        else
                        {
                            // Satırı al ve \r karakterini temizle (Windows satır sonu: \r\n)
                            // [karakterIndeksi..satirSonuIndeksi] range: karakterIndeksi'ten satirSonuIndeksi'e kadar (satirSonuIndeksi dahil değil)
                            satirMetni = tumRaporMetni[karakterIndeksi..satirSonuIndeksi].TrimEnd('\r');
                            karakterIndeksi = satirSonuIndeksi + 1;
                        }

                        cizimNesnesi.DrawString(satirMetni, yaziTipi, fircaRengi, solKenarBoshlugu, yKoordinati);
                        yKoordinati += satirYuksekligi; // Bir sonraki satıra geç
                    }

                    // Henüz yazdırılmamış metin varsa bir sonraki sayfaya geç
                    pe.HasMorePages = karakterIndeksi < tumRaporMetni.Length;
                    yaziTipi.Dispose(); // Font nesnesini bellekten temizle
                };

                // Yazıcı seçim penceresi göster
                var yazdirmaPenceresi = new PrintDialog { Document = yaziciBelgesi };
                if (yazdirmaPenceresi.ShowDialog() == DialogResult.OK)
                {
                    yaziciBelgesi.Print(); // Yazdır
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Yazdırma hatası: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
