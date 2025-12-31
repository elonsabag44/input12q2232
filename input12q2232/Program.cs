using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace input12q2232
{
    internal class Program
    {
        static void Main(string[] args)
        {
            targil5();//כאן בתכלס אני בוחר איזה תרגיל להריץ

        }
        static void targil()
        {
            Console.WriteLine("insert number");
            int number = int.Parse(Console.ReadLine());
            int sum = number + 1;
            int sum2 = number + 2;
            Console.WriteLine("The sum of the number plus one is: " + sum);
            Console.WriteLine("The sum of the number plus two is: " + sum2);
        }
        static void targil2()
        {
            Console.WriteLine("insert3prices");
            double price1 = double.Parse(Console.ReadLine());
            double price2 = double.Parse(Console.ReadLine());
            double price3 = double.Parse(Console.ReadLine());
            double sum = price1 * 0.18 + price2 * 0.18 + price3 * 0.18;
            Console.WriteLine("The total tax is: " + sum);
        }
        static void targil3()
        {
            Console.WriteLine("insert 3 prices");
            double price = double.Parse(Console.ReadLine());
            double price2 = double.Parse(Console.ReadLine());
            double price3 = double.Parse(Console.ReadLine());
            double a = price * 0.15;
            double b = price2 * 0.15;
            double c = price3 * 0.15;
            double sum = a + b + c;
            Console.WriteLine(sum);

        }
        static void targil4()
        {
            Console.Write("inset hours ");
            int hours = int.Parse(Console.ReadLine());

            int price;

            if (hours <= 2)
            {
                price = 12;
            }
            else
            {
                price = 12 + (hours - 2) * 8;
            }

            Console.WriteLine(price);
        }
        static void targil5()
        {
           Console.WriteLine("insert a");
              int a = int.Parse(Console.ReadLine());
              Console.WriteLine("insert b");
                int b = int.Parse(Console.ReadLine());
            Console.WriteLine("insert c");
              int c = int.Parse(Console.ReadLine());
            Console.Write(a);
            Console.Write(b);
            Console.Write(c);
            Console.WriteLine(c+","+a+","+b);
        }
    }
}


