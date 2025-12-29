using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace todo_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string option = "";
            Console.WriteLine("Welcome to The TODO List Program");
            List<string> todoList = new List<string>();

            while (option != "e")
            {
                Console.WriteLine("What Would Like To Do?");
                Console.WriteLine("Enter 1 to Add a Task");
                Console.WriteLine("Enter 2 to Remove a Task");
                Console.WriteLine("Enter 3 to View All Tasks");
                Console.WriteLine("Enter e to Exit The Program");

                option = Console.ReadLine();

                if (option == "1")
                {
                    Console.WriteLine("Eneter The Name of The Task Need To Add");
                    string task = Console.ReadLine();
                    todoList.Add(task);
                    Console.WriteLine("Task sucessfully added to the list");
                    Console.WriteLine("-----------------------------------");

                }
                else if (option == "2")
                {
                    Console.WriteLine("Enter The Task Number to Remove");
                    for (int i = 0; i < todoList.Count; i++)
                    {
                        Console.WriteLine(i + ": " + todoList[i]);
                    }

                    Console.WriteLine("Enter here");
                    int taskNumber = Convert.ToInt32(Console.ReadLine());
                    todoList.RemoveAt(taskNumber);
                    Console.WriteLine("Task remove sucessfully");
                    Console.WriteLine("-----------------------------------");
                }
                else if (option == "3")
                {
                    Console.WriteLine("Current Tasks");
                    for (int i = 0; i < todoList.Count; i++)
                    {
                        Console.WriteLine(todoList[i]);
                    }

                    Console.WriteLine("-----------------------------------");

                }
                else if (option == "e")
                {
                    Console.WriteLine("Exit Program");
                }
                else {
                    Console.WriteLine("Invalid Choice");
                }
            }

            Console.WriteLine("Thank You Using This Program.....");
         }
    }
}
