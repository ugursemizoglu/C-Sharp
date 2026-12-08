namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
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

            Gunler gun = (Gunler)sayi;

            switch(gun)
            {
                case Gunler.Pazar:
                case Gunler.Cumartesi:
                    Console.WriteLine("Hafta sonu,dinlen");
                    break;
                
            }




        }
    }

    enum Gunler
    {
        /* ben Pazartesiyi 1'den başlattım */
        Pazartesi = 1, Salı, Çarşamba, Perşembe, Cuma, Cumartesi, Pazar
    }
}
