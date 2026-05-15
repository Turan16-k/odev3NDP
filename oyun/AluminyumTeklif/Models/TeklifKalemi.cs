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

namespace AluminyumTeklif.Models
{
    // TeklifKalemi = teklif içindeki tek bir malzeme satırı
    // Örneğin: "Kare Profil - 10 metre - 50₺/metre = 500₺"
    public class TeklifKalemi
    {
        // Hangi malzemelerin kullanıldığını bilmek için ID saklıyoruz
        public int MalzemeId { get; set; }

        // Malzemenin adı (teklife eklendikten sonra değişmesin diye kopyalanır)
        public string MalzemeAdi { get; set; } = "";

        // Birimi de kopyalıyoruz, malzeme silinse bile teklif korunur
        public string Birim { get; set; } = "";

        // Teklif anındaki birim fiyat (malzeme fiyatı sonradan değişebilir)
        public decimal BirimFiyat { get; set; }

        // Kaç birim kullanılacağı
        public int Miktar { get; set; }

        // Toplam fiyat = BirimFiyat x Miktar (otomatik hesaplanır, elle girmeyiz)
        // get-only property: sadece okuma yapılabilir, değer atanmaz
        public decimal ToplamFiyat => BirimFiyat * Miktar;
    }
}
