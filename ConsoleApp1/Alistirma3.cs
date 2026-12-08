using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Alistirma3
    {

        public static void Calistir()
        {

            /*
 * Alıştırma 3: Sinema bileti (orta)
    Kullanıcıdan yaşını ve öğrenci olup olmadığını (E/H) sor. Bilet fiyatı decimal olsun:

    6 yaş ve altı → ücretsiz (0)
    7-17 yaş veya öğrenci → 50 TL
    Diğerleri → 100 TL

    Çıktı: Bilet fiyatınız: 50,00 TL gibi olsun.
    Test: 5, H → 0. 10, H → 50. 30, E → 50. 30, H → 100. 6, E → ücretsiz mi, 50 mi? Önce tahmin et, sonra kodun ne yaptığına bak ve sence doğru mu karar ver.
*/

            Console.Write("Yaşınızı Giriniz.. \n");
            int yas = int.Parse(Console.ReadLine());
            Console.Write("Öğrenci misiniz? (E/H)");
            string ogrenci = Console.ReadLine();

            decimal indirimliBilet = 50.00M;
            decimal bilet = 100.00M;
            decimal ucretsiz = 0M;

            if (yas >= 0 && yas <= 6)
            {
                Console.WriteLine($"Bilet Fiyatınız : {ucretsiz} TL");
            }
            else if (yas >= 7 && yas <= 17 || ogrenci == "E" || ogrenci == "e")
            {
                Console.WriteLine($"Bilet Fiyatınız : {indirimliBilet} TL");
            }
            else
            {
                Console.WriteLine($"Bilet Fiyatınız : {bilet} TL");
            }


        }


    }
}
