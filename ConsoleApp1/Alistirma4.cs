using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Alistirma4
    {
        public static void Calistir()
        {

            /* Alıştırma 4: Enum + switch (orta)
                Gunler enum'unu tanımla (Pazartesi'den Pazar'a). Kullanıcıdan 1-7 arası bir sayı al. Sayıyı güne çevir (ipucu: enum 0'dan başlıyor, (Gunler)(sayi - 1)). switch ile:

                Pazartesi → "Haftanın ilk günü, kolay gelsin"
                Cuma → "Yarın hafta sonu!"
                Cumartesi ve Pazar → "Hafta sonu, dinlen"
                Diğerleri → "Sıradan bir hafta içi günü"

                Test: 1, 5, 6, 7, 3. 8 girersen ne olur? Bunu da dene ve gözlemle, düzeltmen gerekmiyor. */

            Console.Write("Bir Sayı Giriniz..\n");
            int sayi = int.Parse(Console.ReadLine());

            if (sayi > 0 && sayi <= 7)
            {
                Gunler gun = (Gunler)sayi;
                switch (gun)
                {
                    case Gunler.Pazar:
                    case Gunler.Cumartesi:
                        Console.WriteLine("Hafta sonu,dinlen");
                        break;
                    case Gunler.Pazartesi:
                        Console.WriteLine("Haftanın ilk günü,kolay gelsin");
                        break;
                    case Gunler.Cuma:
                        Console.WriteLine("Yarın hafta sonu!");
                        break;
                    default:
                        Console.WriteLine("Sıradan bir hafta içi günü");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Geçersiz bir gün girdiniz. Lütfen 1 ile 7 arasında bir rakam giriniz.");
            }

        }


    }
}
