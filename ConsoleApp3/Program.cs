using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace TaskManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> list = new List<string>();

            while (true)
            {
                Console.WriteLine("1. Добавить задачу");
                Console.WriteLine("2. Список задач");
                Console.WriteLine("3. Удалить задачу");
                int op = Convert.ToInt32(Console.ReadLine());

                if (op == 1)
                {
                    Console.WriteLine("Ввести задачу");
                    string task = Console.ReadLine();
                    list.Add(task);
                    continue;
                }
                if (op == 2)
                {
                    Console.WriteLine("Задачи: ");

                    for (int i = 0; i < list.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {list[i]}");
                    }
                    continue;
                }
                if (op == 3)
                {
                    Console.WriteLine("Выберите задачу:");
                    for (int i = 0; i < list.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {list[i]}");
                    }
                    int n = Convert.ToInt32(Console.ReadLine());
                    n--;
                    list.RemoveAt(n);
                    Console.WriteLine("Новый список: ");
                    for (int i = 0; i < list.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {list[i]}");
                    }
                    continue;
                }

            }

        }
    }
}
