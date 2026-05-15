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
    // Malzeme sınıfı - bir malzemenin tüm özelliklerini temsil eder
    // Bu sınıf sayesinde malzeme bilgilerini tek bir yerde tutabiliriz
    public class Malzeme
    {
        // Her malzemenin benzersiz numarası (otomatik artar)
        public int Id { get; set; }

        // Malzemenin adı, örn: "40x40 Kare Profil"
        public string MalzemeAdi { get; set; } = "";

        // Malzemenin cinsi/türü, örn: "Alüminyum", "Cam", "Silikon"
        public string MalzemeCinsi { get; set; } = "";

        // Ölçüm birimi, örn: "metre", "adet", "kg"
        public string Birim { get; set; } = "";

        // Malzemenin birim fiyatı (Türk Lirası cinsinden)
        public decimal Fiyat { get; set; }

        // Depoda kaç adet/metre/kg bulunduğu
        public int StokAdedi { get; set; }

        // Malzemeyi nereden temin ettiğimiz (firma adı)
        public string TeminFirma { get; set; } = "";
    }
}
