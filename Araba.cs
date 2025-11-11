using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Bu sınıf, her bir arabanın özelliklerini tutar (plaka, marka, model, yıl, ücret, durumu).
// Galeri sistemindeki her bir araba bu sınıftan oluşturulur. Bu sınıf sayesinde propertyleri aşağıda belirtilen arabaları(nesneleri) oluşturucam.

namespace GaleriYonetimUygulamasi
{
    internal class Araba//3
    {
                
        public string Plaka { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public string ArabaTipi { get; set; }   // yeni özellik
        public int Yil { get; set; }
        public double GunlukUcret { get; set; }
        public bool KiradaMi { get; set; }
        public int KiralamaSayisi { get; set; } = 0;

        public Araba(string plaka, string marka, string model, string arabaTipi, int yil, double ucret)
        {
            Plaka = plaka;
            Marka = marka;
            Model = model;
            ArabaTipi = arabaTipi;
            Yil = yil;
            GunlukUcret = ucret;
            KiradaMi = false;
        }

        public override string ToString()
        {
            string durum = KiradaMi ? "Kirada" : "Galeride";
            return $"{Plaka,-10} | {ArabaTipi,-10} | {Marka,-10} | {Model,-10} | {Yil,-6} | {GunlukUcret,8:N2} TL | Kiralama: {KiralamaSayisi} | {durum}";
        }
    }
}
