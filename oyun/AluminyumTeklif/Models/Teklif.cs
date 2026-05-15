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

using System;
using System.Collections.Generic;
using System.Linq; // Sum() fonksiyonu için eklendi

namespace AluminyumTeklif.Models
{
    // Teklif sınıfı - müşteriye gönderilecek teklif belgesi
    // İçinde firma bilgisi, proje adı ve kullanılan malzemeler var
    public class Teklif
    {
        // Teklif numarası - her teklif için otomatik olarak 1'den başlar
        public int TeklifNo { get; set; }

        // Teklif verilen müşteri/firma adı
        public string FirmaAdi { get; set; } = "";

        // Yapılacak projenin adı, örn: "Kış Bahçesi", "Teras Kapatma"
        public string ProjeAdi { get; set; } = "";

        // Teklifin oluşturulduğu tarih (varsayılan: bugün)
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        // Teklifte kullanılan malzemelerin listesi
        // Her bir malzeme "TeklifKalemi" nesnesi olarak saklanır
        public List<TeklifKalemi> Kalemler { get; set; } = new();

        // Toplam fiyat = tüm kalemlerin ToplamFiyat değerleri toplanır
        // ?? operatörü: Kalemler null ise 0 döner (hata almamak için)
        public decimal ToplamFiyat => Kalemler?.Sum(k => k.ToplamFiyat) ?? 0;
    }
}
