using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello! What is your name?");
            string input = Console.ReadLine();
            Console.WriteLine("Hello " + input + ", nice to meet you!");
            //---------------------------------------------------------------
            Console.WriteLine("How old are you?");
            string ageInput = Console.ReadLine();
            // TODO: Calculate the birth year of user and display it to the console, and then convert string to int
            try
            {
                int age = Int32.Parse(ageInput);
                int birthYear = 2025 - age;
                Console.WriteLine("Oh, " + ageInput + " so your birth year is " + birthYear);
                // if/else/switch
                /*
                 * Geneeratin X (Gen X): 0-1980
                 * Generatin Y (Millennials): 1981-1996
                 * Generation Z (Gen Z): 1997-2012
                 * Generation Alpha: 2013-present
                 */
                if (birthYear <= 1980)
                {
                    Console.WriteLine("You belong to Generation X!");
                }
                else if (birthYear >= 1981 && birthYear <= 1996)
                {
                    Console.WriteLine("You belong to Generation Y! (Millennials)");
                }
                else if (birthYear >= 1997 && birthYear <= 2012)
                {
                    Console.WriteLine("You belong to Generation Z!");
                }
                else if (birthYear >= 2013)
                {
                    Console.WriteLine("You belong to Generation Alpha!");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Invalid age input. Please enter a valid number.");
            }
        }
    }
}

