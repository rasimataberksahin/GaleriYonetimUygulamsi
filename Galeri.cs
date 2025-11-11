using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GaleriYonetimUygulamasi
{
    internal class Galeri//2 BURASI
    {
        
        public List<Araba> Arabalar { get; set; } = new List<Araba>();//diğer sınıflardan erişilebilir, araba nesnelerinden oluşn bir liste// get set==> hem okunabilir hem değiştiriliebilir.  eşittirin sağ tarafı başta boş bir liste oluşturur.
        public List<Kiralama> Kiralamalar { get; set; } = new List<Kiralama>();

        public Galeri()
        {
        //  Galeride hazır bulunan 3 araba (örnek başlangıç verisi)
        Arabalar.Add(new Araba("34ATA907", "BMW", "X5", "SUV", 2022, 2500));
        Arabalar.Add(new Araba("06TC456", "Mercedes", "C200", "Sedan", 2021, 1800));
        Arabalar.Add(new Araba("20AHZ353", "Volkswagen", "Golf", "Hatchback", 2020, 1200));
        }
        

        //-----------------------------------//
        // --------  PLAKA KONTROLÜ  --------//  
        //-----------------------------------//        
        private bool PlakaGecerliMi(string plaka)
        {
            // 1️ Boş veya sadece boşluk mu kontrolü
            if (plaka == null || plaka == "" || plaka.Replace(" ", "") == "")
                return false;

            // 2️ Boşlukları sil, büyük harfe çevir
            plaka = plaka.Trim().ToUpper();//trim boşlukları siler

            // 3️ Uzunluk kontrolü (6 ile 8 arası olmalı)
            if (plaka.Length < 6 || plaka.Length > 8)
                return false;

            // 4️ İlk iki karakter şehir kodu olmalı (sayı)
            string sehirKoduStr = plaka.Substring(0, 2);//0 dan 2. karaktere kadadr kadar plaka kodu olduğunu gösteriyor.
            int plakaKodu;
            if (!int.TryParse(sehirKoduStr, out plakaKodu))//ilk iki karakter sayıya dönüyo mu
                return false;

            if (plakaKodu < 1 || plakaKodu > 81)
                return false;

            // 5️ Harf kısmı (şehir kodundan sonra gelen harfler) ve QWXĞÇİÖÜŞ OLMAMALI.            
            int i = 2;
            string harfKismi = "";

            while (i < plaka.Length && char.IsLetter(plaka[i]))
            {
                //  Türkçe veya geçersiz harf içeriyorsa reddet
                char c = plaka[i];
                if ("QWXĞÇİÖÜŞ".Contains(c))
                    return false;

                harfKismi += c;
                i++;
            }

            int harfBitis = i;

            // 6️ Rakam kısmı
            while (i < plaka.Length && char.IsDigit(plaka[i]))
                i++;

            // 7 Eğer hâlâ karakter kaldıysa → yanlış sırada harf/rakam var
            if (i != plaka.Length)
                return false;

            // 8️ Harf kısmı 1–3 karakter arası olmalı 
            int harfUzunlugu = harfBitis - 2;
            if (harfUzunlugu < 1 || harfUzunlugu > 3)
                return false;

            // 9️ Rakam kısmı 2–4 karakter arası olmalı
            int rakamUzunlugu = plaka.Length - harfBitis;
            if (rakamUzunlugu < 2 || rakamUzunlugu > 4)
                return false;

            //  Hepsi geçtiyse plaka geçerli
            return true;
        }




        //-----------------------------------//
        // --- ARABA EKLE ---
        //-----------------------------------//               
        public void ArabaEkle()
        {
            // Bu metot, kullanıcıdan araba bilgilerini alarak yeni bir araba oluşturur ve listeye ekler.
            // Her girdi adımında hata kontrolü yapılır; plaka, yıl, ücret gibi alanlar geçerli değilse kullanıcıdan tekrar istenir.
            // try-catch yapısı, programın çökmesini engelleyip olası hataları kullanıcıya düzgünce gösterir.

            try//programın kapanmayıp, düzgün bir şekilde hata mesajı vermesi için. kullanmasak da olurdu.
            {
                string plaka; // Kullanıcının girdiği plaka bilgisini tutacak değişken.

                while (true) // Geçerli plaka girilene kadar döner.
                {
                    Console.Write("Plakayı yazınız (boşluksuz): ");
                    plaka = Console.ReadLine().ToUpper(); // Plakayı büyük harfe çevirerek standart hale getirir.

                    // Plaka formatı geçerli değilse kullanıcı uyarılır. Bunu da yukarıdad yazdığımız geçerlilik metodunu kullanarqak kontrol ediyoruz.
                    if (!PlakaGecerliMi(plaka))
                    {
                        Console.WriteLine(" Geçersiz plaka formatı! Örnek: 34ABC123");
                        continue; // Döngü başa döner.
                    }

                    // Eğer bu plaka zaten sistemde varsa, ikinci kez eklenmesine izin verilmez.
                    if (Arabalar.Any(a => a.Plaka == plaka)) // any → Listedeki elemanlardan en az biri bu koşulu sağlıyor mu?
                    {
                        Console.WriteLine(" Bu plaka zaten sistemde kayıtlı!");
                        continue;
                    }

                    break; // Plaka hem geçerli hem de benzersizse döngüden çıkılır.
                }

                // Marka bilgisi alınıyor, ilk harfi büyük olacak şekilde formatlanıyor.
                Console.Write("Marka: ");
                string marka = Console.ReadLine().Trim(); // Trim() → baştaki ve sondaki boşlukları siler.
                if (!string.IsNullOrEmpty(marka))
                    marka = char.ToUpper(marka[0]) + marka.Substring(1).ToLower(); // İlk harf büyük, kalan küçük.

                // Model bilgisi alınıyor, aynı formatlama işlemi uygulanıyor.
                Console.Write("Model: ");
                string model = Console.ReadLine().Trim();
                if (!string.IsNullOrEmpty(model))
                    model = char.ToUpper(model[0]) + model.Substring(1).ToLower();

                // Kullanıcıdan araba tipi seçimi istenir.
                // Switch-case yapısı, kullanıcının seçimine göre tipi belirler.
                string arabaTipi = "";
                while (true)
                {
                    Console.WriteLine("\nAraba Tipi Seçiniz:");
                    Console.WriteLine("1 - Sedan");
                    Console.WriteLine("2 - Hatchback");
                    Console.WriteLine("3 - SUV");
                    Console.Write("Seçiminiz: ");

                    string secim = Console.ReadLine();

                    switch (secim)
                    {
                        case "1":
                            arabaTipi = "Sedan"; // Sedan 
                            break;

                        case "2":
                            arabaTipi = "Hatchback"; // Hatchback 
                            break;

                        case "3":
                            arabaTipi = "SUV"; // SUV 
                            break;

                        default:
                            // Kullanıcı yanlış tuşa bastıysa uyarı verilir ve tekrar istenir.
                            Console.WriteLine(" Geçersiz seçim! Lütfen 1, 2 veya 3 giriniz.");
                            continue;
                    }
                    break;
                }

                // Arabanın yılı kontrol edilir. 1950’den küçük veya mevcut yıldan büyük olamaz.
                int yil;
                while (true)
                {
                    Console.Write("Yıl: ");
                    // int.TryParse → metin girdisini sayıya dönüştürmeye çalışır. Dönüşüm başarısız olursa hata vermez, false döner.
                    if (!int.TryParse(Console.ReadLine(), out yil) || yil < 1950 || yil > DateTime.Now.Year)
                    {
                        Console.WriteLine($"Geçersiz yıl! 1950 - {DateTime.Now.Year} arası olmalı.");
                        continue;
                    }
                    break;
                }

                // Günlük ücret kısmı. Sayı değilse veya 0'dan küçükse kullanıcı uyarılır.
                double ucret;
                while (true)
                {
                    Console.Write("Günlük Ücret (TL): ");

                    // Replace("TL", "") → Kullanıcı “500TL” yazsa bile sadece “500” olarak işler.
                    // Trim() → Boşlukları temizler.
                    string input = Console.ReadLine().Replace("TL", "").Trim();

                    // double.TryParse → metni double'a çevirmeye çalışır. Eğer sayı değilse veya sıfırdan küçükse tekrar ister.
                    if (!double.TryParse(input, out ucret) || ucret <= 0)
                    {
                        Console.WriteLine(" Geçersiz ücret girişi!");
                        continue;
                    }
                    break;
                }

                // Tüm bilgiler alındıysa yeni araba nesnesi oluşturulup listeye eklenir.
                Arabalar.Add(new Araba(plaka, marka, model, arabaTipi, yil, ucret));

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($" {plaka} plakalı ({arabaTipi}) araba başarıyla eklendi!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($" Araba ekleme sırasında bir hata oluştu: {ex.Message}");
                Console.ResetColor();
            }
        }





        //-----------------------------------//
        // --- ARABA SİL ---
        //-----------------------------------//
        // Bu metot, kullanıcı tarafından girilen plakaya ait arabayı sistemden siler.
        // Ancak dikkat: eğer araba şu anda kiradaysa, güvenlik için silinmesine izin verilmez.
        // Böylece hem veri bütünlüğü korunur hem de kiralama geçmişi bozulmaz.
        public void ArabaSil(string plaka)
        {          
            var araba = Arabalar.FirstOrDefault(a => a.Plaka == plaka); // FirstOrDefault → listeyi baştan tarar, ilk eşleşeni döndürür; yoksa null döner.

            if (araba == null)//eğer araba bulunamadıysa kullanıcıya hata mesajı döndürür.
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Araba bulunamadı!");
                Console.ResetColor();
                return;
            }

            // Eğer araba kiradaysa, silinemez!
            if (araba.KiradaMi)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($" {plaka} plakalı araba şu anda kirada olduğu için silinemez!");
                Console.ResetColor();
                return;
            }

            // Araba kirada değilse güvenli şekilde silinir
            Arabalar.Remove(araba);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"{plaka} plakalı araba başarıyla silindi.");
            Console.ResetColor();
        }



        //-----------------------------------//
        // --- ARABA KİRALA ---
        //-----------------------------------//
        // Kullanıcıdan kaç gün kiralayacağını alır ve kiralama süresi boyunca araba kirada görünür.        
        public void ArabaKirala(string plaka, Musteri musteri)
        {
            var araba = Arabalar.FirstOrDefault(a => a.Plaka == plaka && !a.KiradaMi);//linq kullanıyoruz. a--> araba nesnesi, => demek şu nesneye göre şu işlemi yap demek.

            if (araba == null)
            {
                Console.WriteLine(" Araba bulunamadı veya zaten kirada!");
                return;
            }

            //tc kontrolü ekleme
            while(musteri.Tc.Length !=11 || !musteri.Tc.All(char.IsDigit))//olmayadabilirdi. öylesine ekledik.
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Geçersiz TC girdiniz. Tekrar deneyiniz.");
                Console.ResetColor();

                Console.Write("Geçerli bir tc giriniz:");
                musteri.Tc = Console.ReadLine();
            }

            // Kaç günlüğüne kiralanacağını kullanıcıdan alıyoruz
            int gunSayisi;
            while (true)
            {
                Console.Write("Kaç günlüğüne kiralanacak: ");
                if (int.TryParse(Console.ReadLine(), out gunSayisi) && gunSayisi > 0)//Bu satır, kullanıcıdan alınan girdiyi sayısal ve pozitif bir değer mi diye kontrol eder; hem sayı değilse hem de 0 veya negatifse reddeder.
                    break;
                Console.WriteLine(" Lütfen geçerli bir gün sayısı giriniz!");
            }

            // Araba kirada olarak işaretlenir
            araba.KiradaMi = true;
            araba.KiralamaSayisi++;


            // Kiralama nesnesi oluşturulur
            var kiralama = new Kiralama(araba, musteri, DateTime.Now);
            kiralama.BitisTarihi = DateTime.Now.AddDays(gunSayisi); // kiralama süresi hesaplanır
            kiralama.KiralamaSuresiGun = gunSayisi; // yeni property, aşağıda tanımlayacağız

            Kiralamalar.Add(kiralama);

            Console.WriteLine($" {plaka} plakalı araba {gunSayisi} günlüğüne {musteri.AdSoyad} tarafından kiralandı.");
        }



        //-----------------------------------//
        // --- ARABA TESLİM AL ---
        //-----------------------------------//
        // Bu metod, belirtilen plakaya sahip arabanın kiralama sürecini bitirir.
        // Araba teslim alındığında artık "kirada" değil, tekrar "galeride" olur.
        // Ayrıca toplam kiralama ücreti hesaplanır ve ekrana yazdırılır.
        public void ArabaTeslimAl(string plaka)//program.cs te açıkladık neden böyle yaptığımızı.
        {
            var kiralama = Kiralamalar.FirstOrDefault(k => k.Araba.Plaka == plaka && k.AktifMi);
            if (kiralama != null)// Eğer böyle bir kiralama varsa (yani null değilse)
            {
                kiralama.AktifMi = false;//kiralamanın artık aktif olmadığını işaretledik. çünkü araba artık teslim edildi.
                kiralama.BitisTarihi = DateTime.Now;//toplam ücret hesaplanırken kullanılır.
                kiralama.Araba.KiradaMi = false;
                Console.WriteLine($" {plaka} plakalı araba teslim alındı. Toplam Ücret: {kiralama.ToplamUcret()} TL");
            }
            else Console.WriteLine(" Aktif kiralama bulunamadı!");
        }



        //-----------------------------------//
        // --- LİSTELER ---
        //-----------------------------------//   

       //sadece kirada olan arabalaarı listeler
        public void KiradakiArabalar() =>
            ListeYazdir(Arabalar.Where(a => a.KiradaMi), "Kiradaki Arabalar");

        //sadece galeride olan arabalaarı listeler
        public void GaleridekiArabalar() =>
            ListeYazdir(Arabalar.Where(a => !a.KiradaMi), "Galerideki Arabalar");

        //tüm arabaları listeler
        public void TumArabalar() =>
            ListeYazdir(Arabalar, "Tüm Arabalar");

        //listeyazidr metodu yukarıidaki üç metodun hepsi tarafından kullanılır.
        private void ListeYazdir(IEnumerable<Araba> liste, string baslik)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n--- {baslik} ---\n");//hangi liste gösterildiğini başlıkta belirtir.
            Console.ResetColor();
            if (!liste.Any())
            {
                Console.WriteLine("Liste boş.");//eleman sayısı sıfırdan büyük mü kontrol eder değilse mesaj yazra.
            }
            else 
                foreach (var a in liste) 
                    Console.WriteLine(a);
        }



        //-----------------------------------//
        // ------------- RAPOR --------------//
        //-----------------------------------//  
        
        
        public void BilgileriGoster()//yukarının güncellenmmiş hali, burada alt başlık var ve tablo daha düzenli
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;

            // Üst çerçeve
            Console.WriteLine("+------------------------------------------------------------+");
            Console.WriteLine("|                    GALERİ DURUM RAPORU                    |");
            Console.WriteLine("+------------------------------------------------------------+");

            // ALT BAŞLIK (TARİH İLE)
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($" GENEL DURUM RAPORU — ({DateTime.Now:dd MMMM yyyy, HH:mm})");
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("--------------------------------------------------------------");

            Console.ForegroundColor = ConsoleColor.White;

            // Bilgileri satır satır hizalı şekilde yaz
            Console.WriteLine($"| Toplam Araba Sayısı      : {Arabalar.Count,-5}                       |");
            Console.WriteLine($"| Kiradaki Arabalar        : {Arabalar.Count(a => a.KiradaMi),-5}      |");
            Console.WriteLine($"| Galerideki Arabalar      : {Arabalar.Count(a => !a.KiradaMi),-5}     |");
            Console.WriteLine($"| Toplam Kiralama Sayısı   : {Kiralamalar.Count,-5}                    |");
            Console.WriteLine($"| En Çok Kiralanan Araba   : {Arabalar.OrderByDescending(a => a.KiralamaSayisi).FirstOrDefault()?.Plaka ?? "Yok"}");//ekstra

            double toplamGelir = Kiralamalar.Where(k => !k.AktifMi).Sum(k => k.ToplamUcret());

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("+------------------------------------------------------------+");
            Console.WriteLine($"| Toplam Gelir (Tamamlanan Kiralamalar) : {toplamGelir,10:N2} TL |");
            Console.WriteLine("+------------------------------------------------------------+");

            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"| Rapor Tarihi: {DateTime.Now:dd MMMM yyyy, HH:mm:ss}              |");
            Console.WriteLine("+------------------------------------------------------------+");

            Console.ResetColor();
        }




        //-----------------------------------//
        // ------- KİRALAMA İPTAL -----------// 
        //-----------------------------------//
        // Bu metod, verilen plakaya ait aktif bir kiralamayı iptal eder.
        // İptal edildiğinde araba yeniden "galeride" görünür hale gelir ve kiralama kaydı "aktif değil" (pasif) olarak işaretlenir.     
        public void KiralamaIptal(string plaka)
        {
            var kiralama = Kiralamalar.FirstOrDefault(k => k.Araba.Plaka == plaka && k.AktifMi); // Kiralamalar listesinde, plakası verilen arabaya ait ve aktif durumda olan kiralamayı arıyoruz. FirstOrDefault → koşula uyan ilk kiralamayı getirir, yoksa null döner.
            //k burada liste elemanı demek.
            //k ==> şu anda kontrol edilen kiralama nesnesi
            //k.Araba==> o kiralamanın içindeki araba nesnesi
            //k.Araba.Plaka==> o arabanın plakası
            //plaka==> metot parametresinden gelen kullanıcı girişi (örneğin "34ABC123")
            if (kiralama != null)
            {
                kiralama.AktifMi = false;            // kiralama pasif hale gelir
                kiralama.Araba.KiradaMi = false;     // araba artık galeride görünür
                kiralama.BitisTarihi = DateTime.Now; // iptal zamanı teslim tarihi gibi kaydedilir

                Console.WriteLine($"{plaka} plakalı arabanın kiralaması iptal edildi!");
            }
            else
            {
                Console.WriteLine("Bu plakaya ait aktif kiralama bulunamadı!");
            }
        }
    }
}

