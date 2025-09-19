using System;
namespace HW_16_9_25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentDAL dal = new StudentDAL();
            int menuItem = 0;

            do
            {
                Console.WriteLine("\nChoose from following:");
                Console.WriteLine("1. Input Student");
                Console.WriteLine("2. Display Students");
                Console.WriteLine("3. Exit");

                Console.Write("Enter your choice: ");
                try
                {
                    menuItem = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Invalid input, please enter a number 1-3.");
                    continue; // loop wapis chala jaayega
                }

                if (menuItem == 1)
                {
                    Console.Write("Enter Id: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Enter Name: ");
                    string name = Console.ReadLine();

                    Console.Write("Enter Age: ");
                    int age = int.Parse(Console.ReadLine());

                    Console.Write("Enter Department: ");
                    string dept = Console.ReadLine();

                    Student std = new Student(id, name, age, dept);
                    dal.Input(std);
                    Console.WriteLine("Student added successfully!");
                }
                else if (menuItem == 2)
                {
                    Console.WriteLine("\n--- Student List ---");
                    dal.GetStudents();
                }
                else if (menuItem == 3)
                {
                    Console.WriteLine("Exiting... Goodbye!");
                }
                else
                {
                    Console.WriteLine("Invalid choice! Please try again.");
                }

            } while (menuItem != 3);
        }
    }
}
