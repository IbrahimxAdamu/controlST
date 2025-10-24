using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace controlStructureAssign
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice = 0;

            //continue to run code until the users chooses 4========
            while (choice != 4) { 
                Console.Clear();
            
                Console.WriteLine("====SIMPLE MENU PROGRAM====");
                Console.WriteLine("1. Calculate Sum (1 to N)");
                Console.WriteLine("2. Check even or odd");
                Console.WriteLine("3. Print Multiplication Table");
                Console.WriteLine("4. Exit");

                Console.WriteLine("\nPlease make your choice");
                choice= Convert.ToInt32(Console.ReadLine());

                Console.WriteLine();

                Console.Clear();

                switch (choice){
                    case 1:
                        Console.Write("Enter positive number: ");
                        int num = Convert.ToInt32(Console.ReadLine());

                        int sum = 0;

                        for (int i =1; i<= num; i++)
                        {
                            sum += i;
                        }

                        Console.WriteLine($"Sum of numbers from 1 to {num} = {sum}");

                        if (num == 0)
                        {
                            Console.WriteLine(" Edge CAse: The sum of numbers 1 to 0 is 0");  
                        }

                        break;

                        case 2:
                        //check even or odd number using if/else =======
                        Console.WriteLine( "Enter a number");
                        int number = Convert.ToInt32(Console.ReadLine());

                        if (number % 2 == 0)
                        {
                            Console.WriteLine($"{number} is even");
                        }

                        else
                        {
                            Console.WriteLine($"{number} is odd");
                        }
                        break;

                        case 3:

                        /* Print multiplication table while using loop*/

                        Console.WriteLine("Enter a number");
                        int newNumber =Convert.ToInt32(Console.ReadLine());

                        int count = 1;
                        while (count <= 10)
                        {
                            Console.WriteLine($"{newNumber}x{count}={newNumber*count}");
                            count++;
                        }
                        break ;

                        case 4:
                        Console.WriteLine("Goodbye🕊");
                        break ;

                        default:
                        Console.WriteLine("Invalid code");
                        break;


                }
                System.Threading.Thread.Sleep(1500);


            }
        }
    }
}
