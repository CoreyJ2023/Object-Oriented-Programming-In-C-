/**
 * Programmer:      Corey Jenkins
 * Date:            September 16 2025
 * Filename:        KilometersConverter.cs
 */

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace KilometersConverter
{
    class KilometersConverter
    {
        public double Kilo
        { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int kilometers;
            Console.WriteLine("Enter kilometers: ");
            kilometers = Convert.ToInt16(Console.ReadLine());

            while (kilometers <= 0)
            {
                Console.WriteLine("An error has occurred!");
                Console.WriteLine("Enter kilometers:");
                kilometers = Convert.ToInt16(Console.ReadLine());
            }
            KilometersConverter MyFormula = new KilometersConverter();
            MyFormula.Kilo = 0.2614;
            double miles;
            miles = MyFormula.Kilo * kilometers;
            double milesConverter = (miles * 100 / 100);
            Console.WriteLine(milesConverter);

            Console.ReadKey();

        }

    }
}
