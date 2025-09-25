/**
 * Programmer:      Corey Jenkins
 * Date:            September 12, 2025
 * Filename:        AreaRectangle.cs
 * Purpose:         To calculate the area of two rectangles. Uses: encapsulation, properties and input validations.
**/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AreaRectangle
{
    class AreaRectangle
    {
        private int rectangleWidth;
        private int rectangleLength;

        public int RecWid
        { get; set; }
        public int RecLen
        { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            int length1;
            int width1;
            int length2;
            int width2;
         
            Console.WriteLine("Enter the length of the first rectangle: ");
            length1 = Convert.ToInt32(Console.ReadLine());

            while(length1 <= 0)
            {
                Console.WriteLine("You have entered a non-negative number or zero");
                Console.WriteLine("Please enter a positive number");
                Console.WriteLine("Enter the length of the first rectangle: ");
                length1 = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter the width of the first rectangle: ");
            width1 = Convert.ToInt32(Console.ReadLine());

            while (width1 <= 0)
            {
                Console.WriteLine("You have entered a non-negative number or zero");
                Console.WriteLine("Please enter a positive number");
                Console.WriteLine("Enter the width of the first rectangle: ");
                width1 = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter the length of the second rectangle: ");
            length2 = Convert.ToInt32(Console.ReadLine());

            while (length2 <= 0)
            {
                Console.WriteLine("You have entered a non-negative number or zero.");
                Console.WriteLine("Please enter a positive number.");
                Console.WriteLine("Enter the length of the second rectangle: ");
                length2 = Convert.ToInt32(Console.ReadLine());
            }

            Console.WriteLine("Enter the width of the second rectangle: ");
            width2 = Convert.ToInt32(Console.ReadLine());
            
            while(width2 <= 0)
            {
                Console.WriteLine("You have entered a non-negative number or zero.");
                Console.WriteLine("Please enter a postitive number.");
                Console.WriteLine("Enter the width of the second rectangle: ");
                width2 = Convert.ToInt32(Console.ReadLine());
            }

            while(length1 == width1)
            {
                Console.WriteLine("This is as square and not a rectangle as the length and width are equal or you have entered zero for both.");

                Console.WriteLine("Enter the length of the first rectangle: ");
                length1 = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Enter the width of the first rectangle: ");
                length1 = Convert.ToInt32(Console.ReadLine());
            }

            while(length2 == width2)
            {
                Console.WriteLine("This is as square and not a rectangle as the length and width are equal or you have entered zero for both.");
                Console.WriteLine("Enter the length of the second rectangle: ");
                length2 = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Enter the width of the second rectangle: ");
                width2 = Convert.ToInt32(Console.ReadLine());
            }

            AreaRectangle MyShape1 = new AreaRectangle();
            AreaRectangle MyShape2 = new AreaRectangle();

            MyShape1.RecLen = length1;
            MyShape1.RecWid = width1;
            MyShape2.RecLen = length2;
            MyShape2.RecWid = width2;

            int areaOfRectangle1 = length1 * width1;
            int areaOfRectangle2 = length2 * width2;

            Console.WriteLine("The length of the first rectangle is: " + (MyShape1.RecLen)+ ".");
            Console.WriteLine("The width of the first rectangle is: " + MyShape1.RecWid + ".");

            Console.WriteLine("The length of the second rectangle is " + MyShape2.RecLen + ".");
            Console.WriteLine("The width of the second rectangle is " + MyShape2.RecWid + ".");
    
            if(areaOfRectangle1 == areaOfRectangle2)
            {
                Console.WriteLine("The areas of the two rectangles are the same.");
            }
            else
            {
                Console.WriteLine("The area of the two rectangles are not the same." + areaOfRectangle1 + " and " + areaOfRectangle2 + ".");
        
            }

            Console.ReadKey();
        }

    }
}
