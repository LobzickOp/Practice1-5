using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Практична1_Зд5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Гамай");

            Console.Write("Введіть число a: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введіть число b: ");
            double b = Convert.ToDouble(Console.ReadLine());

            Console.WriteLine($"\nДо обміну: a = {a}, b = {b}");

            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine($"Після обміну: a = {a}, b = {b}");


        }
    }
}
