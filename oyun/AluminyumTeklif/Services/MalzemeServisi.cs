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

using System.Collections.Generic;
using System.IO;           // Dosya okuma/yazma için
using System.Linq;         // Max(), Where() gibi LINQ fonksiyonları için
using System.Text.Json;    // JSON serialize/deserialize için
using AluminyumTeklif.Models;

namespace AluminyumTeklif.Services
{
    // Malzeme işlemlerini yöneten servis sınıfı
    // Tüm CRUD (Ekleme, Okuma, Güncelleme, Silme) işlemleri burada
    public class MalzemeServisi
    {
        // JSON dosyasının tam yolunu tutan değişken
        private readonly string _dosyaYolu;

        // Silme işleminde malzemenin teklifte kullanılıp kullanılmadığını
        // kontrol etmek için TeklifServisi'ne ihtiyacımız var
        private readonly TeklifServisi _teklifServisi;

        // Constructor - sınıf oluşturulurken çalışır
        // Veri klasörü yoksa otomatik olarak oluşturur
        public MalzemeServisi(TeklifServisi teklifServisi)
        {
            _teklifServisi = teklifServisi;

            // Programın çalıştığı klasörün altında "data" klasörü oluşturuyoruz
            string dataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "data");

            // Klasör yoksa oluştur (ilk çalıştırmada bu kod devreye girer)
            if (!Directory.Exists(dataDir))
            {
                Directory.CreateDirectory(dataDir);
            }

            // JSON dosyasının tam yolunu belirliyoruz
            _dosyaYolu = Path.Combine(dataDir, "malzemeler.json");
        }

        // Tüm malzemeleri JSON dosyasından okur ve liste olarak döner
        public List<Malzeme> Listele()
        {
            try
            {
                // Dosya henüz oluşturulmamışsa boş liste döndürülüyor
                if (!File.Exists(_dosyaYolu))
                {
                    return new List<Malzeme>();
                }

                // Dosyayı oku
                string jsonMetni = File.ReadAllText(_dosyaYolu);

                // Dosya boşsa boş liste döndürülüyor
                if (string.IsNullOrWhiteSpace(jsonMetni))
                {
                    return new List<Malzeme>();
                }

                // JSON metnini Malzeme listesine dönüştür (deserialize)
                // PropertyNameCaseInsensitive: büyük/küçük harf farkını görmezden gelir
                var jsonAyarlari = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                return JsonSerializer.Deserialize<List<Malzeme>>(jsonMetni, jsonAyarlari) ?? new List<Malzeme>();
            }
            catch
            {
                // Dosya bozuksa hata vermek yerine boş liste dön
                return new List<Malzeme>();
            }
        }

        // Malzeme listesini JSON dosyasına yazar (tüm listeyi günceller)
        public void Kaydet(List<Malzeme> malzemeler)
        {
            // WriteIndented: JSON dosyasını okunabilir formatta yazar (girintili)
            var jsonAyarlari = new JsonSerializerOptions { WriteIndented = true };
            string jsonMetni = JsonSerializer.Serialize(malzemeler, jsonAyarlari);
            File.WriteAllText(_dosyaYolu, jsonMetni);
        }

        // Yeni malzeme ekler
        // Id'yi otomatik olarak bir artırıyoruz, elle girmek gerekmiyor
        public void Ekle(Malzeme eklenecekMalzeme)
        {
            // Mevcut listeyi al
            var malzemeListesi = Listele();

            // Yeni Id = mevcut en büyük Id + 1 (liste boşsa 1'den başla)
            eklenecekMalzeme.Id = malzemeListesi.Count > 0 ? malzemeListesi.Max(x => x.Id) + 1 : 1;

            // Listeye ekle ve dosyaya kaydet
            malzemeListesi.Add(eklenecekMalzeme);
            Kaydet(malzemeListesi);
        }

        // Mevcut bir malzemeyi günceller (Id'ye göre bulur ve değiştirir)
        public void Guncelle(Malzeme guncelMalzeme)
        {
            var malzemeListesi = Listele();

            // Aynı Id'li malzemeyi listede bul (indeks numarasını al)
            int malzemeIndeksi = malzemeListesi.FindIndex(x => x.Id == guncelMalzeme.Id);

            // Bulunduysa güncelleniyor ve kaydediliyor
            if (malzemeIndeksi >= 0)
            {
                malzemeListesi[malzemeIndeksi] = guncelMalzeme; // Eski malzemeyi yenisiyle değiştir
                Kaydet(malzemeListesi);
            }
        }

        // Malzeme siler - ama önce tekliflerde kullanılıyor mu diye kontrol eder!
        // Eğer kullanılıyorsa silmez ve false döner, yoksa siler ve true döner
        public bool Sil(int id)
        {
            // Önce tekliflerde kullanılıp kullanılmadığı kontrol ediliyor
            if (_teklifServisi.MalzemeKullaniliyorMu(id))
            {
                return false; // Kullanılıyor, silme işlemi yapılmadı
            }

            var malzemeListesi = Listele();

            // Silinecek malzemeyi bul
            int malzemeIndeksi = malzemeListesi.FindIndex(x => x.Id == id);

            // Bulunduysa listeden çıkarılıyor ve dosya güncelleniyor
            if (malzemeIndeksi >= 0)
            {
                malzemeListesi.RemoveAt(malzemeIndeksi);
                Kaydet(malzemeListesi);
            }
            return true; // Silme başarılı
        }

        // Malzeme adı, cinsi veya temin firmasına göre arama yapar
        // Büyük/küçük harf ve Türkçe karakter farkını gözetmez
        public List<Malzeme> Ara(string arananMetin)
        {
            // Arama metni boşsa tüm listeyi döndürülüyor
            if (string.IsNullOrWhiteSpace(arananMetin))
            {
                return Listele();
            }

            // Türkçe karakter için tr-TR kültürü kullanarak küçük harfe çevir
            // (örn: "İ" harfi İngilizce kültürde "i" olmaz, "ı" olur - bu yüzden tr-TR şart)
            string kucukHarfArama = arananMetin.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));

            // Malzeme adı, cinsi veya temin firması aramayı içeriyorsa listeye al
            return Listele().Where(m =>
                m.MalzemeAdi.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")).Contains(kucukHarfArama) ||
                m.MalzemeCinsi.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")).Contains(kucukHarfArama) ||
                m.TeminFirma.ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR")).Contains(kucukHarfArama)
            ).ToList();
        }
    }
}
