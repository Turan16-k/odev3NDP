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

using AluminyumTeklif.Forms;

namespace AluminyumTeklif;

// Ana program sınıfı - uygulamanın başladığı yer
static class Program
{
    // STAThread: Windows Forms uygulamaları için zorunlu bir özellik
    // Tek iş parçacıklı (Single Thread Apartment) modda çalışmasını sağlar
    [STAThread]
    static void Main()
    {
        // Windows Forms'u başlatmak için gerekli ayarları yap (DPI, görsel stiller vs.)
        ApplicationConfiguration.Initialize();

        // Ana formu aç ve uygulama burada çalışmaya devam eder
        Application.Run(new AnaSayfa());
    }
}
