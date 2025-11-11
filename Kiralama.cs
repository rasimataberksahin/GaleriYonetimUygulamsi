using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaleriYonetimUygulamasi
{
    internal class Kiralama//4
    {
        //--ÖZELLİKLER (PROPERTIES)--//
        public Araba Araba { get; set; }
        public Musteri Musteri { get; set; }
        public DateTime BaslangicTarihi { get; set; }
        public DateTime? BitisTarihi { get; set; }
        public bool AktifMi { get; set; }
        public int KiralamaSuresiGun { get; set; }


        //--YAPICI METOD (CONSTRUCTOR)--//
        // yeni bir kiralama başlatıldığında, bu metot otomatik olarak çalışır.
        // Aşağıda gösterilen hangi araba, hangi müşeri tarafından, ne zaman kiralanmış, bu bilgiler tutulur.
        public Kiralama(Araba araba, Musteri musteri, DateTime baslangic)
        {
            Araba = araba;
            Musteri = musteri;
            BaslangicTarihi = baslangic;
            AktifMi = true;
        }


        //--UCRET HESAPLAMA METODU--//
        //toplam kiralama ücretini hesaplar. (kaç gün kiralandıysa günlük ücretiyle çarpılır.)
        //7 veya 30 gün üzeri kiralamalarda indirim uygulanır.
        public double ToplamUcret()
        {
            int gun = KiralamaSuresiGun;

            double toplam = gun * Araba.GunlukUcret;

            // İndirim sistemi bu şekildedir.
            if (gun >= 30)
            {
                Console.WriteLine("30 gün üzeri kiralamalarda %25 indirim uygulandı!");
                toplam *= 0.75;
            }
            else if (gun >= 7)
            {
                Console.WriteLine("7 gün üzeri kiralamalarda %10 indirim uygulandı!");
                toplam *= 0.90;
            }

            return toplam;
        }

    }
}
