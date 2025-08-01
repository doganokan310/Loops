using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loops
{
    class Program
    {
        static void Main(string[] args)
        {

            int i;
            for (i = 1; i <= 5; i++)
            {
             Console.WriteLine("C# Eğitim Kampı");
            }
            for (int i = 1; i <= 20; i++)
            {
            Console.WriteLine(i);
            }
            Console.Write("lütfen ekrana yazılmasını istediğiniz adedi giriniz:");
            int finishValue = int.Parse(Console.ReadLine());
            for (int i = 1; i <=finishValue ; i++)
            {
            Console.WriteLine("Yaşasın Cumhuriyet");
            }
            #region For Döngüsü
            int totalvalue = 0;
            for (int i = 1; i <= 10; i++)
            {
            Console.WriteLine(totalvalue);
            }
            int count = 0;
            for (int i = 1; i <= 50; i++)
            {
            if(i%7==0)
            {
            count++; 
            }
            }
            Console.WriteLine(count);
            #endregion
            #region While Döngüsü
            int i = 1;
            while (i <= 10)
            {
                Console.WriteLine("Merhaba Döngüler");
                i++;
            }
            #endregion

            Console.Read();
        }
    }
}
