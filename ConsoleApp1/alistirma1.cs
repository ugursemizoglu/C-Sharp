using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class alistirma1
    {
        public static void Calistir()
        {

            Console.Write("Bir Sayı Giriniz.. \n");
            int sayi = int.Parse(Console.ReadLine());

            string ciftMitekMi = sayi % 2 == 0 ? "Çift" : "Tek";

            if (sayi > 0)
            {
                Console.WriteLine($"Pozitif ve {ciftMitekMi}");
            }
            else if (sayi < 0)
            {
                Console.WriteLine($"Negatif ve {ciftMitekMi}");
            }
            else
            {
                Console.WriteLine($"Sayı Sıfır ve {ciftMitekMi}");
            }

        }

    }
}
