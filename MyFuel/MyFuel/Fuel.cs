/**
 * Programmer:      Corey Jenkins
 * Date:            September 12, 2025
 * Filename:        Fuel.cs
 * Purpose:         A C# program that contains: Encapculation, Properties, Input Validations in Object-Oriented Programming.
**/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MyFuel
{
    class Fuel
    {
        private string nameOfGas;
        private float priceofGas;

        public string gasName
        { get; set; }

        public double gasPrice
        { get; set; }

    }

    class Program
    {
        static void Main(string[] args)
        {
            string gasNameRegular = "Regular";
            string gasNamePlus = "Plus";
            string gasNameSupreme = "Supreme";

            double gasPriceRegular = 3.99;
            double gasPricePlus = 4.99;
            double gasPriceSupreme = 5.99;

            int fuelSelect;

            Console.WriteLine("Please select a fuel grade:");
            Console.WriteLine("1 for regular.");
            Console.WriteLine("2 for plus.");
            Console.WriteLine("3 for surpreme.");
            fuelSelect = Convert.ToInt16(Console.ReadLine());
            while(fuelSelect < 1 || fuelSelect > 3)
            {
                Console.WriteLine("An error has occurred. Please select 1, 2, or 3.");
                Console.WriteLine("Please select a fuel grade:");
                Console.WriteLine("1 for regular.");
                Console.WriteLine("2 for plus.");
                Console.WriteLine("3 for surpreme.");
            }

            Fuel myFuelNameRegular = new Fuel();
            Fuel myFuelPriceRegular = new Fuel();

            Fuel myFuelNamePlus = new Fuel();
            Fuel myFuelPricePlus = new Fuel();

            Fuel myFuelNameSupreme = new Fuel();
            Fuel myFuelPriceSupreme = new Fuel();

            switch (fuelSelect)
            {
                case 01:
                
                    myFuelNameRegular.gasName = gasNameRegular;
                    myFuelPriceRegular.gasPrice = gasPriceRegular;

                    double gasRegularGallons;
                    double total;
               
                    Console.WriteLine("You have selected:" + myFuelNameRegular.gasName);
                    Console.WriteLine("Enter the amount of gallons:");
                    gasRegularGallons = Convert.ToInt16(Console.ReadLine());
                    while(gasRegularGallons < 1)
                    {
                        Console.WriteLine("An error has occurred.");
                        Console.WriteLine("Please enter a positive number.");
                        Console.WriteLine("Pelase enter the amount of gallons:");
                        gasRegularGallons = Convert.ToInt16(Console.ReadLine());
                    }

                    total = gasRegularGallons * myFuelPriceRegular.gasPrice;
                    Console.WriteLine("Thank you for fueling.");
                    Console.WriteLine("Here is your total: " + total);
                    break;

                case 02:
               
                    myFuelNamePlus.gasName = gasNamePlus;
                    myFuelPricePlus.gasPrice = gasPricePlus;

                    double gasPlusGallons;
                    double totalPlus;
                 
                    Console.WriteLine("You have selected:" + myFuelNamePlus.gasName);
                    Console.WriteLine("Enter the amount of gallons:");
                    gasPlusGallons = Convert.ToInt16(Console.ReadLine());
                    while (gasPlusGallons < 1)
                    {
                        Console.WriteLine("An error has occurred.");
                        Console.WriteLine("Please enter a positive number.");
                        Console.Write("Pelase enter the amount of gallons:");
                        gasRegularGallons = Convert.ToInt16(Console.ReadLine());
                    }

                    totalPlus = gasPlusGallons * myFuelPricePlus.gasPrice;
                    Console.WriteLine("Thank you for fueling.");
                    Console.WriteLine("Here is your total: " + totalPlus);
                    break;

                case 03:

                    myFuelNameSupreme.gasName = gasNameSupreme;
                    myFuelPriceRegular.gasPrice = gasPriceSupreme;

                    double gasSupremeGallons;
                    double totalSupreme;

                    Console.WriteLine("You have selected:" + myFuelNameSupreme.gasName);
                    Console.WriteLine("Enter the amount of gallons: ");
                    gasSupremeGallons = Convert.ToInt16(Console.ReadLine());
                    while (gasSupremeGallons < 1)
                    {
                        Console.WriteLine("An error has occurred.");
                        Console.WriteLine("Please enter a positive number.");
                        Console.WriteLine("Pelase enter the amount of gallons:");
                        gasRegularGallons = Convert.ToInt16(Console.ReadLine());
                    }
                    totalSupreme = gasSupremeGallons * myFuelPriceRegular.gasPrice;
                    Console.WriteLine("Thank you for fueling.");
                    Console.WriteLine("Here is your total: " + totalSupreme);
                    break;
            }

            Console.ReadKey();
        }
    }
}
