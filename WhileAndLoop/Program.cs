using System;

namespace WhileAndLoop
{
    class Program
    {
        static void Main(string[] args)
        {
            // Variables
            int startNumber;
            int endNumber;
            int counter;
            string? input;

            // ----- Get Start Number safely -----
            Console.Write("Enter the Start Number: ");
            input = Console.ReadLine();

            while (!int.TryParse(input, out startNumber))
            {
                Console.Write("Invalid number. Enter the Start Number again: ");
                input = Console.ReadLine();
            }

            // ----- Get End Number safely -----
            Console.Write("Enter the End Number: ");
            input = Console.ReadLine();

            while (!int.TryParse(input, out endNumber))
            {
                Console.Write("Invalid number. Enter the End Number again: ");
                input = Console.ReadLine();
            }

            // Output start and end info
            Console.WriteLine($"\nCounting from {startNumber} to {endNumber}:\n");

            // Set counter
            counter = startNumber;

            // While loop
            while (counter <= endNumber)
            {
                Console.WriteLine("Counter = " + counter);
                counter++; // increment
            }

            Console.WriteLine("\nLoop complete!");
            Console.ReadLine();
        }
    }
}
