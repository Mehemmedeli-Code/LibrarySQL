using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManager.Application.Utilities
{
    public static class Helper
    {


        //-------------- Menu Methods --------------\\

        //Print Main Menu
        public static void PrintMainMenu()
        {
            Console.WriteLine("--------- Main Menu ---------");
            Console.WriteLine("1. Create Book");
            Console.WriteLine("2. Delete Book");
            Console.WriteLine("3. Get Book by Id");
            Console.WriteLine("4. Show All Books");
            Console.WriteLine("5. Create Author");
            Console.WriteLine("6. Show All Authors");
            Console.WriteLine("7. Show Author's Books");
            Console.WriteLine("8. Reserve Book");
            Console.WriteLine("9. Reservation List");
            Console.WriteLine("10.Change Reservation Status");
            Console.WriteLine("11.User's Reservations List");

            Console.WriteLine("0. Exit");
            Console.WriteLine("------------------------------");
            ColorfulWrite("Please select an option: ", ConsoleColor.Cyan);
        }


        //Pause Console
        public static void Pause()
        {
            ColorfulWriteLine("Press any key to continue...", ConsoleColor.Magenta);
            Console.ReadKey(true);
        }

        //Loading bar
        static void LoadingBar()
        {
            Console.WriteLine("Loading...");
            Console.ForegroundColor = ConsoleColor.Magenta;

            for (int i = 0; i <= 20; i++)
            {
                Console.Write("\r[" + new string('=', i) + new string(' ', 20 - i) + $"] {i * 5}%");
                Console.Beep(500 + i * 20, 50);
                Thread.Sleep(100);
            }

            Console.ResetColor();
            Console.WriteLine("\nREADY\n");
        }




        //Colored WriteLine
        public static void ColorfulWriteLine(string str, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.WriteLine(str);
            Console.ResetColor();
        }

        //Colored Write
        public static void ColorfulWrite(string str, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(str);
            Console.ResetColor();
        }


        //--------- Method get user choice ---------\\


        //Get User Yes or NO Choice
        public static bool GetYesNoChoice()
        {
            ColorfulWriteLine("(Y / N)", ConsoleColor.Yellow);
            string choice = Console.ReadLine().Trim().ToLower();
            if (choice == "y" || choice == "yes")
            {
                return true;
            }

            else if (choice == "n" || choice == "no")
            {
                return false;
            }

            else
            {
                ColorfulWriteLine("Invalid input. Please enter 'Yes' or 'No' ", ConsoleColor.DarkRed);
                return GetYesNoChoice();
            }
        }

        //Get String Input
        public static string GetStringInput()
        {
            string value = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(value))
            {
                ColorfulWriteLine("Please enter a valid String.", ConsoleColor.DarkRed);
                value = Console.ReadLine();
            }
            value = value.Trim();
            return value;
        }
        public static string GetStringInputCanNull()
        {
            string value = Console.ReadLine();
            value = value.Trim();
            return value;
        }





        //Get Decimal Input
        public static decimal GetDecimalInput()
        {
            decimal value;
            while (!decimal.TryParse(Console.ReadLine(), out value))
            {
                ColorfulWriteLine("Please enter a valid number.", ConsoleColor.DarkRed);
            }
            return value;
        }

        //Get Int Input
        public static int GetIntInput()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                ColorfulWriteLine("Please enter a valid number.", ConsoleColor.DarkRed);

            }
            return value;
        }
        //--------- Check Input Methods ---------\\

        //Check Positive Number
        public static decimal IsPositiveDecilamNumber()
        {
            while (true)
            {
                decimal value = GetDecimalInput();
                if (value < 0)
                {
                    Console.Clear();
                    ColorfulWriteLine("Invalid input. Please enter a positive number.", ConsoleColor.DarkRed);
                }
                else
                    return value;

            }
        }
        public static int IsPositiveIntNumber()
        {
            while (true)
            {
                int value = GetIntInput();
                if (value < 0)
                {
                    Console.Clear();
                    ColorfulWriteLine("Invalid input. Please enter a positive number.", ConsoleColor.DarkRed);
                }
                else
                    return value;
            }
        }







    }
}
