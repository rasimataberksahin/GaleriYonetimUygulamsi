using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaleriYonetimUygulamasi
{
    //müşteri bilgilerinin tutulduğu class tır.
    internal class Musteri//5
    {
        //PROPERTIES
        public string AdSoyad { get; set; }
        public string Tc { get; set; }


        //YAPICI- CONTRUCTOR METOD-//
        public Musteri(string ad, string tc)
        {
            AdSoyad = ad;
            Tc = tc;           
        }
    }
}
