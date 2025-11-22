using Restuarant_pruje;
using System;
using System.Collections.Generic;

namespace Restaurant_pruje
{

    enum MenuKategori
    {
        Corba,
        AnaYemek,
        tatlılar,
        Icecek
    }
    class Program
    {
        static Garson Oğuz = new Garson();
        static List<Masa> masalar = new List<Masa>();
        static List<Yemek> tumSiparisler = new List<Yemek>();
        static double gunlukKazanc = 0;


        static void Main(string[] args)
        {


            //Menüler Bölümü
            List<Yemek> corbalar = new List<Yemek>
            {
                new Yemek { Id = 1, Ad = "Mercimek", Fiyat = 100 },
                new Yemek { Id = 2, Ad = "Ezogelin", Fiyat = 90 },
                new Yemek { Id = 3, Ad = "Yayla", Fiyat = 155 },
                new Yemek { Id = 4, Ad = "işkembe Corba", Fiyat = 200 }
            };

            List<Yemek> anaYemekler = new List<Yemek>
            {
                new Yemek { Id = 1, Ad = "Karnıyarık", Fiyat = 180 },
                new Yemek { Id = 2, Ad = "Adana Kebap", Fiyat = 220 },
                new Yemek { Id = 3, Ad = "Tavuk Şiş", Fiyat = 160 },
                new Yemek { Id = 4, Ad = "Dana kuzu Köfte", Fiyat = 300 }
            };

            List<Yemek> Tatlılar = new List<Yemek>
            {
                new Yemek { Id = 1, Ad = "Sütlaç", Fiyat = 50 },
                new Yemek { Id = 2, Ad = "Kadayıf", Fiyat = 95 },
                new Yemek { Id = 1, Ad = "Künefe", Fiyat = 110 },
                new Yemek { Id = 1, Ad = "ŞekerPare", Fiyat = 90 }
            };

            List<Yemek> icecekler = new List<Yemek>
            {
                new Yemek { Id = 1, Ad = "Ayran", Fiyat = 25 },
                new Yemek { Id = 2, Ad = "Kola", Fiyat = 65 },
                new Yemek { Id = 3, Ad = "Su", Fiyat = 10 },
                new Yemek { Id = 1, Ad = "Fanta", Fiyat = 60 },
                new Yemek { Id = 1, Ad = "Sprite", Fiyat = 50 },
            };


            while (true)
            {
                Console.Clear();
                Console.WriteLine("RESTAURAT");
                Oğuz.Konus("Hoş geldiniz efendim, restaurantımıza teşriflerinizden şeref duyduk!");
                Console.WriteLine("1 - Yeni Müşteri(Sipariş Al)\r\n2 - Hesap Al\r\n3 - Z Raporu\r\n4 - Çıkış\r\nSeçiminiz:");

                string secim = Console.ReadLine();

                if (secim == "1")
                {
                    YeniMusteri(corbalar, anaYemekler, Tatlılar, icecekler);
                }
                else if (secim == "2")
                {
                    HesapAl();
                }
                else if (secim == "3")
                {
                    ZRaporu();
                }
                else if (secim == "4")
                {
                    Oğuz.Konus("Yine bekleriz efendim, Allah’a emanet olun!");
                    break;
                }
                else
                {
                    Oğuz.Konus("yanlış seçim yaptınız efendim");
                }

                Console.WriteLine("\nDevam etmek için bir tuşa göm");
                Console.ReadLine();

                for (int i = 1; i <= 5; i++)
                {
                    Masa masa = new Masa();
                    masa.Id = i;
                    masa.Kapasite = i * 2;
                    masalar.Add(masa);
                }
            }
        }

        static void YeniMusteri(List<Yemek> corbalar, List<Yemek> anaYemekler,
                                List<Yemek> salatalar, List<Yemek> icecekler)
        {
            Oğuz.Konus("Kaç kişisiniz efendim?");
            int kisiSayisi = Convert.ToInt32(Console.ReadLine());


            Masa uygunMasa = null;

            foreach (Masa masa in masalar)
            {
                if (masa.DoluMu == false && masa.Kapasite >= kisiSayisi)
                {
                    uygunMasa = masa;
                    break;
                }
            }

            if (uygunMasa == null)
            {
                Oğuz.Konus("Maalesef şu an yerimiz yok efendim, biraz bekler misiniz?");
                return;
            }

            uygunMasa.DoluMu = true;
            Oğuz.Konus($"Buyurun {uygunMasa.Id}. masamıza geçebilirsiniz, hoş geldiniz!");


            for (int kisi = 1; kisi <= kisiSayisi; kisi++)
            {
                Console.WriteLine($"\n{kisi}. kişinin siparişi:");

                bool siparisDevam = true;
                while (siparisDevam)
                {
                    Oğuz.Konus("Menümüzden seçim yapabilirsiniz:");
                    Console.WriteLine("1 - Çorbalar\r\n2 - Ana Yemekler\r\n3 - Tatlılar\r\n4 - İçecekler\r\nSeçiminiz:");
                    int menuSecim = Convert.ToInt32(Console.ReadLine());

                    List<Yemek> secilenListe = null;

                    if (menuSecim == 1)
                    { secilenListe = corbalar; }
                    else if (menuSecim == 2)
                    { secilenListe = anaYemekler; }
                    else if (menuSecim == 3)
                    { secilenListe = salatalar; }
                    else if (menuSecim == 4)
                    { secilenListe = icecekler; }


                    Console.WriteLine("\nSeçenekler:");
                    foreach (Yemek yemek in secilenListe)
                    {
                        Console.WriteLine(yemek.Id + " - " + yemek.Ad + " = " + yemek.Fiyat + " TL");
                    }

                    Console.Write("Hangi ürünü istersiniz? (numara): ");
                    int yemekNo = Convert.ToInt32(Console.ReadLine());

                    Yemek secilenYemek = null;
                    foreach (Yemek y in secilenListe)
                    {
                        if (y.Id == yemekNo)
                        {
                            secilenYemek = y;
                            break;
                        }
                    }

                    if (secilenYemek != null)
                    {
                        uygunMasa.Siparisler.Add(secilenYemek);
                        uygunMasa.Hesap += secilenYemek.Fiyat;
                        tumSiparisler.Add(secilenYemek);
                        Console.WriteLine(secilenYemek.Ad + " eklendi!");
                    }
                    else
                    {
                        Console.WriteLine("Böyle bir yemek yok!");
                    }

                    Console.Write("Başka bir şey ister misiniz? (e/h): ");
                    string cevap = Console.ReadLine().ToLower();
                    if (cevap == "h")
                    {
                        siparisDevam = false;
                    }
                }
            }

            Console.WriteLine($"\n{uygunMasa.Id}. masanın toplam hesabı: {uygunMasa.Hesap} TL");
        }


        static void HesapAl()
        {
            Oğuz.Konus("Hesap isteyen masa var mı efendim?");
            bool varMi = false;

            foreach (Masa masa in masalar)
            {
                if (masa.DoluMu)
                {
                    Console.WriteLine(masa.Id + ". Masa - Hesap: " + masa.Hesap + " TL");
                    varMi = true;
                }
            }

            if (!varMi)
            {
                Oğuz.Konus("Öyle bir dolu masa yok efendim.");
                return;
            }

            Console.Write("\nHesap hangi masadan alınacak? ");
            int masaNo = Convert.ToInt32(Console.ReadLine());

            Masa hesapMasa = null;
            foreach (Masa m in masalar)
            {
                if (m.Id == masaNo && m.DoluMu)
                {
                    hesapMasa = m;
                    break;
                }
            }

            if (hesapMasa == null)
            {
                Oğuz.Konus("Öyle bir dolu masa yok efendim.");
                return;
            }

            Console.WriteLine($"\n{hesapMasa.Id}. Masa Hesabı = {hesapMasa.Hesap} TL");
            Console.WriteLine("Siparişler:");


            foreach (Yemek y in hesapMasa.Siparisler)
            {
                Console.WriteLine(" - " + y.Ad + " = " + y.Fiyat + " TL");
            }

            Console.Write("\nÖdeme alındı mı? (e/h): ");
            if (Console.ReadLine().ToLower() == "e")
            {
                double odenenMiktar = hesapMasa.Hesap;
                gunlukKazanc += odenenMiktar;

                hesapMasa.Hesap = 0;
                hesapMasa.Siparisler.Clear();
                hesapMasa.DoluMu = false;
                Console.WriteLine($"         +{odenenMiktar} TL kasaya girdi");
                Console.WriteLine("Toplam Günlük Kazanç: " + gunlukKazanc + " TL");
                Console.WriteLine("Masa boşaltıldı. İyi günler dileriz!");
            }
        }
        static void ZRaporu()
        {
            Console.WriteLine("\n Z RAPORU ");

            int doluMasaSayisi = 0;

            foreach (Masa m in masalar)
            {
                if (m.DoluMu)
                {
                    gunlukKazanc += m.Hesap;
                    doluMasaSayisi++;
                }
            }
            Oğuz.Konus("Buyurun patronum, Z raporu hazır:");
            Console.WriteLine("Dolu masa sayısı   : " + doluMasaSayisi);
            Console.WriteLine("Toplam Kazanc        : " + gunlukKazanc + " TL");
            Console.WriteLine("Verilen sipariş adedi: " + tumSiparisler.Count);


            if (tumSiparisler.Count > 0)
            {
                string enCokAd = "";
                int enCokAdet = 0;


                List<string> kontrolEdilenler = new List<string>();

                foreach (Yemek y in tumSiparisler)
                {
                    bool zatenYazildi = false;
                    for (int j = 0; j < kontrolEdilenler.Count; j++)
                    {
                        if (kontrolEdilenler[j] == y.Ad)
                        {
                            zatenYazildi = true;
                            break;
                        }
                    }
                    if (zatenYazildi)
                        continue;

                    int adet = 0;
                    foreach (Yemek y2 in tumSiparisler)
                    {
                        if (y2.Ad == y.Ad) adet++;
                    }

                    if (adet > enCokAdet)
                    {
                        enCokAdet = adet;
                        enCokAd = y.Ad;
                    }

                    kontrolEdilenler.Add(y.Ad);
                }

                Console.WriteLine("En çok satılan     : " + enCokAd + " (" + enCokAdet + " adet)");
            }
        }
    }
}
/*
           *** RESTAURANT OTOMASYONU ****
           * Toplam 5 masa olacak. Masalarda kişi sınırlaması YOK. Her masa kendinden önceki masa dolu     ise     müşteri oturtulacak
           * Çorbalar:Mercimek:40, Yayla: 45, Ezogelin:54.5 gibi 5 menü yazılacak.
           * Merhaba hoşgeldiniz ifadesi kaç müşteri olduğunu öğrenilecek. Her grupdaki müşterilere ayrı       ayrı    menüler listelenecek ve seçim sonrası başka arzunuz var mı? sorusu sorulacak. 
              * Evet ise yeniden menüler listlenecek ve seçim istenecek. 
              * Hayır cevabı alınırsa diğer müşteriye geçilecek.
           * Sipariş alma işlemi bittiğinde yeni müşteri var mı? veya Hesap Al

           * Z Raporu
           * En Fazla Tercih Edilen Ürün
           */
