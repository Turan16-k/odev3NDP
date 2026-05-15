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

using System.IO;        // Dosya okuma/yazma için
using System.Linq;      // LINQ sorguları için (Any, Max vb.)
using System.Text.Json; // JSON işlemleri için
using AluminyumTeklif.Models;

namespace AluminyumTeklif.Services
{
    // Teklif işlemlerini yöneten servis sınıfı
    // Teklif oluşturma, silme, güncelleme ve arama buradan yapılır
    public class TeklifServisi
    {
        // Tekliflerin saklandığı JSON dosyasının tam yolu
        private readonly string _dosyaYolu;

        // Constructor - sınıf oluşturulunca çalışır
        // Veri klasörü yoksa oluşturur
        public TeklifServisi()
        {
            // Programın bulunduğu klasör altında "data" klasörü kullanıyoruz
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

            // Klasör daha önce oluşturulmamışsa oluşturuluyor
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            // Tekliflerin kaydedileceği dosyanın yolunu belirle
            _dosyaYolu = Path.Combine(dataDir, "teklifler.json");
        }

        // Tüm teklifleri dosyadan okur ve liste halinde geri döner
        public List<Teklif> Listele()
        {
            try
            {
                // Dosya yoksa (ilk çalıştırma) boş liste dönülüyor
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<Teklif>();
                }

                // Dosyayı oku
                string jsonMetni = File.ReadAllText(_dosyaYolu);

                // İçerik boşsa boş liste dönülüyor
                if (string.IsNullOrWhiteSpace(jsonMetni))
                {
                    return new List<Teklif>();
                }

                // JSON'u Teklif listesine çevir
                var jsonAyarlari = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<Teklif>>(jsonMetni, jsonAyarlari) ?? new List<Teklif>();
            }
            catch
            {
                // Herhangi bir hata olursa boş liste döndür (program çökmez)
                return new List<Teklif>();
            }
        }

        // Teklif listesini JSON dosyasına kaydeder
        public void Kaydet(List<Teklif> teklifler)
        {
            // WriteIndented: JSON dosyası düzgün okunabilir formatta olsun
            var jsonAyarlari = new JsonSerializerOptions { WriteIndented = true };
            string jsonMetni = JsonSerializer.Serialize(teklifler, jsonAyarlari);
            File.WriteAllText(_dosyaYolu, jsonMetni);
        }

        // Yeni teklif ekler, TeklifNo otomatik atanır
        public void Ekle(Teklif eklenecekTeklif)
        {
            var teklifListesi = Listele();

            // En büyük TeklifNo'ya 1 ekle; hiç teklif yoksa 1'den başla
            eklenecekTeklif.TeklifNo = teklifListesi.Count > 0 ? teklifListesi.Max(x => x.TeklifNo) + 1 : 1;

            teklifListesi.Add(eklenecekTeklif);
            Kaydet(teklifListesi);
        }

        // Var olan teklifi günceller (TeklifNo'ya göre bulur)
        public void Guncelle(Teklif guncelTeklif)
        {
            var teklifListesi = Listele();

            // Güncellenecek teklifin listedeki sırasını bul
            int teklifIndeksi = teklifListesi.FindIndex(x => x.TeklifNo == guncelTeklif.TeklifNo);

            // Eğer teklif bulunursa güncelleniyor
            if (teklifIndeksi >= 0)
            {
                // Eski teklifi yenisiyle değiştir
                teklifListesi[teklifIndeksi] = guncelTeklif;
                Kaydet(teklifListesi);
            }
        }

        // Belirtilen numaralı teklifi siler
        public void Sil(int teklifNo)
        {
            var teklifListesi = Listele();

            // Silinecek teklifin indeksini bul
            int teklifIndeksi = teklifListesi.FindIndex(x => x.TeklifNo == teklifNo);

            // Eğer teklif bulunursa siliniyor
            if (teklifIndeksi >= 0)
            {
                teklifListesi.RemoveAt(teklifIndeksi);
                Kaydet(teklifListesi); // Güncel listeyi dosyaya yaz
            }
        }

        // Firma adı veya proje adına göre teklif arar
        // Her iki alan için de ayrı ayrı filtre uygular
        public List<Teklif> Ara(string firmaAdiAranan, string projeAdiAranan)
        {
            var teklifListesi = Listele();

            // Türkçe karakter desteği için tr-TR kültürü kullanıyoruz
            var turkceKultur = System.Globalization.CultureInfo.GetCultureInfo("tr-TR");

            // Firma adı girilmişse filtreleniyor
            if (!string.IsNullOrWhiteSpace(firmaAdiAranan))
            {
                teklifListesi = teklifListesi.Where(teklif => teklif.FirmaAdi.ToLower(turkceKultur).Contains(firmaAdiAranan.ToLower(turkceKultur))).ToList();
            }

            // Proje adı girilmişse filtreleniyor (firma filtresi üzerine eklenir)
            if (!string.IsNullOrWhiteSpace(projeAdiAranan))
            {
                teklifListesi = teklifListesi.Where(teklif => teklif.ProjeAdi.ToLower(turkceKultur).Contains(projeAdiAranan.ToLower(turkceKultur))).ToList();
            }

            return teklifListesi;
        }

        // Belirtilen malzeme herhangi bir teklifte kullanılıyor mu kontrol eder
        // MalzemeServisi bu fonksiyonu silme işlemi öncesinde çağırır
        public bool MalzemeKullaniliyorMu(int malzemeId)
        {
            // Tüm teklifleri gez, içinde bu malzeme geçiyor mu bak
            return Listele().Any(teklif => teklif.Kalemler != null && teklif.Kalemler.Any(kalem => kalem.MalzemeId == malzemeId));
        }
    }
}
