namespace GaleriYonetimUygulamasi
{
    internal class Program //Program sınıfı Galeri sınıfını kullanarak sistemi yönetir. Uygulamanın başlangıç noktasıdır.
    {
        static void Main(string[] args)//1
        {
            Galeri galeri = new Galeri();// galeri sınıfından bir nesne oluşturddum. bu nesne aracılığıyla araba ekleme kiralama ve silme gib işlemleri yöneteceğiz.

            char secim;//kullanıcının menüde yaptığı seçimleri tutacak değişken.
            do
            {
                Console.Clear();//ekranı her menü gösteriminde temizleyerek sade bir görünüm sunar.
                Console.ForegroundColor = ConsoleColor.Cyan;

                Console.WriteLine("╔══════════════════════════════════════════════════╗");//unicode
                Console.WriteLine("║            PAPAZIN ÇAYIRI OTOMASYON              ║");
                Console.WriteLine("╠══════════════════════════════════════════════════╣");

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("║  [K]   Araba Kirala                              ║");
                Console.WriteLine("║  [T]   Araba Teslim Al                           ║");
                Console.WriteLine("║  [R]   Kiradaki Arabaları Listele                ║");
                Console.WriteLine("║  [M]   Galerideki Arabaları Listele              ║");
                Console.WriteLine("║  [A]   Tüm Arabaları Listele                     ║");
                Console.WriteLine("║  [I]   Kiralama İptali                           ║");
                Console.WriteLine("║  [Y]   Araba Ekle                                ║");
                Console.WriteLine("║  [S]   Araba Sil                                 ║");
                Console.WriteLine("║  [G]   Bilgileri Göster                          ║");
                Console.WriteLine("║  [X]   Çıkış                                     ║");
                Console.WriteLine("╚══════════════════════════════════════════════════╝");

                Console.ForegroundColor = ConsoleColor.Yellow;// sarı renkte yazar
                Console.Write("\nLütfen Seçiminizi Giriniz: ");
                Console.ResetColor();// seçimi sıfırlar.

                secim = char.ToUpper(Console.ReadKey().KeyChar);//küçük harf girerse bile kabul eder.
                Console.WriteLine();

                switch (secim)//while var x değilken devam edecek anlamına geliyor.
                {
                    case 'K':
                        Console.Write("Kiralanacak Araba Plakası: ");
                        Console.WriteLine();

                        string plakaK = Console.ReadLine().ToUpper();//plakaKiralanacak
                        Console.Write("Müşteri Ad Soyad: ");
                        Console.WriteLine();
                        string ad = Console.ReadLine();
                        Console.Write("Müşteri TC: ");
                        Console.WriteLine();
                        string tc = Console.ReadLine();
                        galeri.ArabaKirala(plakaK, new Musteri(ad, tc));
                        break;

                    case 'T':
                        Console.Write("Teslim Alınacak Arabanın Plakası: ");
                        string plakaT = Console.ReadLine().ToUpper();//plakaTeslim alınacak 
                        galeri.ArabaTeslimAl(plakaT); //araba teslim aldı eskiden. teslim et yaptık. çünkü araba listele dediğinde kiradaki araba gözükmüyodu. 
                        break;

                    case 'R': galeri.KiradakiArabalar();// bunlar metodları çağıracak sadece metodlar da galeri.cs de tanımlı.
                        break;

                    case 'M': galeri.GaleridekiArabalar(); 
                        break;

                    case 'A': galeri.TumArabalar(); 
                        break;

                    case 'I': Console.WriteLine();
                        Console.Write("İptal edilecek araba plakası: ");
                        string plakaI = Console.ReadLine().ToUpper();//plakannın da kodlarını büyütüyoruz.
                        galeri.KiralamaIptal(plakaI);//bu da bir metod.
                        break;

                    case 'Y': galeri.ArabaEkle(); 
                        break;

                    case 'S':
                        Console.Write("Silinecek Araba Plakası: ");
                        string plakaS = Console.ReadLine().ToUpper();
                        galeri.ArabaSil(plakaS);
                        break;

                    case 'G': galeri.BilgileriGoster(); 
                        break;

                    case 'X': Console.WriteLine("Programdan çıkılıyor..."); 
                        break;

                    default: Console.WriteLine("❌ Geçersiz seçim!"); 
                        break;
                }

                if (secim != 'X')//döngünün herhangi bir tuşa(x dışında) başa sarmasını sağlar. Bu durumda ana menüye dönülür.
                {
                    Console.WriteLine("\nDevam etmek için bir tuşa bas...");
                    Console.ReadKey();
                }

            } while (secim != 'X');
        }
    }
}
