using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Alistirma2
    {

        public static void Calistir()
        {

            Console.Write("Bir Not Giriniz.. \n");
            int not = int.Parse(Console.ReadLine());

            if (not >= 90 && not <= 100)
            {
                Console.WriteLine("AA");
            }
            else if (not >= 80)
            {
                Console.WriteLine("BB");
            }
            else if (not >= 70)
            {
                Console.WriteLine("CC");
            }
            else if (not >= 50)
            {
                Console.WriteLine("DD");
            }
            else if (not >= 0)
            {
                Console.WriteLine("FF");
            }
            else
            {
                Console.WriteLine("Geçersiz Not");
            }

        }




        }
}
