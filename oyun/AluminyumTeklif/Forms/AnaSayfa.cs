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

using System.Drawing;
using System.IO;
using System.Windows.Forms;
using AluminyumTeklif.Services;

namespace AluminyumTeklif.Forms
{
    // Ana sayfa formu - uygulamanın ilk açılan ekranı
    public class AnaSayfa : Form
    {
        // Servis nesnelerini burada tanımlıyoruz
        // readonly: bir kez atandıktan sonra değişmez
        private readonly TeklifServisi _teklifServisi;
        private readonly MalzemeServisi _malzemeServisi;

        // Constructor - form oluşturulunca çalışır
        public AnaSayfa()
        {
            // Önce TeklifServisi, sonra MalzemeServisi oluşturulmalı
            // Çünkü MalzemeServisi, TeklifServisi'ne ihtiyaç duyuyor
            _teklifServisi = new TeklifServisi();
            _malzemeServisi = new MalzemeServisi(_teklifServisi);

            // Form bileşenlerini oluştur ve yerleştir
            InitializeComponent();
        }

        // Tüm kontrolleri (butonlar, etiketler vb.) oluşturan metot
        // Normalde bu kod Visual Studio Designer tarafından otomatik üretilir
        // Biz burada elle yazdık
        private void InitializeComponent()
        {
            // Pencerenin başlık çubuğunda görünen metin
            this.Text = "Alüminyum Doğrama Atölyesi - Teklif & Fiyatlandırma Sistemi";

            // Pencere boyutu: 700 piksel genişlik, 500 piksel yükseklik
            this.Size = new Size(700, 500);

            // Ekranın ortasında açılsın
            this.StartPosition = FormStartPosition.CenterScreen;

            // Boyutu değiştirilemez pencere (sabit boyut)
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            // Büyüt butonu devre dışı
            this.MaximizeBox = false;

            // Uygulama genelinde kullanılacak yazı tipi
            this.Font = new Font("Segoe UI", 9f);

            // Arka plan rengi beyaz
            this.BackColor = Color.White;

            // --- ÜST PANEL (Başlık Alanı) ---
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,   // Formun üstüne yapış
                Height = 100,
                BackColor = Color.FromArgb(33, 150, 243) // Mavi renk
            };

            // Ana başlık yazısı
            var lblBaslik = new Label
            {
                Text = "Alüminyum Doğrama Atölyesi",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 20f, FontStyle.Bold),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 55
            };

            // Alt başlık yazısı
            var lblAltyazi = new Label
            {
                Text = "Teklif & Fiyatlandırma Sistemi",
                ForeColor = Color.FromArgb(220, 235, 255), // Açık mavi
                Font = new Font("Segoe UI", 11f),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            };

            // Alt başlıktan önce ana başlığı ekle (Dock düzeni için sıra önemli)
            pnlHeader.Controls.Add(lblAltyazi);
            pnlHeader.Controls.Add(lblBaslik);

            // --- ORTA PANEL (Butonlar) ---
            var pnlCenter = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(60, 40, 60, 20)
            };

            // Malzeme Yönetimi butonu - mavi renk
            var btnMalzeme = new Button
            {
                Text = "🔧  Malzeme Yönetimi",
                Size = new Size(520, 80),
                Location = new Point(40, 40),
                BackColor = Color.FromArgb(33, 150, 243),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Cursor = Cursors.Hand // Üzerine gelince el işareti çıksın
            };
            btnMalzeme.FlatAppearance.BorderSize = 0; // Kenarlık olmasın
            // Butona tıklanınca MalzemeListForm'u aç
            btnMalzeme.Click += (s, e) =>
            {
                var malzemeFormu = new MalzemeListForm(_malzemeServisi);
                malzemeFormu.ShowDialog(this); // ShowDialog: form kapanana kadar bu form bekler
            };

            // Teklif Yönetimi butonu - yeşil renk
            var btnTeklif = new Button
            {
                Text = "📋  Teklif Yönetimi",
                Size = new Size(520, 80),
                Location = new Point(40, 145),
                BackColor = Color.FromArgb(76, 175, 80),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnTeklif.FlatAppearance.BorderSize = 0;
            // Butona tıklanınca TeklifListForm'u aç
            btnTeklif.Click += (s, e) =>
            {
                var teklifFormu = new TeklifListForm(_teklifServisi, _malzemeServisi);
                teklifFormu.ShowDialog(this);
            };

            pnlCenter.Controls.Add(btnMalzeme);
            pnlCenter.Controls.Add(btnTeklif);

            // --- ALT DURUM ÇUBUĞU ---
            // Kullanıcıya veri dosyalarının nerede olduğunu gösterir
            var statusStrip = new StatusStrip
            {
                BackColor = Color.FromArgb(245, 245, 245)
            };

            string veriDizini = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

            var statusLabel = new ToolStripStatusLabel
            {
                Text = $"Veri dizini: {veriDizini}",
                Spring = true, // Kalan boşluğu doldur
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.Gray
            };
            statusStrip.Items.Add(statusLabel);

            // Kontrolleri forma ekle (eklenme sırası görünüşü etkiler)
            this.Controls.Add(pnlCenter);
            this.Controls.Add(pnlHeader);
            this.Controls.Add(statusStrip);
        }
    }
}
