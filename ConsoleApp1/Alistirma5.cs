using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class Alistirma5
    {

        public static void Calistir()
        {

            Console.Write("Bir Yıl Giriniz..\n");
            int yil = int.Parse(Console.ReadLine());

            if ((yil % 4 == 0 && yil % 100 != 0) || (yil % 400 == 0))
            {
                Console.WriteLine("Artık yıldır.");
            }
            else
            {
                Console.WriteLine("Artık yıl değildir.");
            }

        }


    }
}
