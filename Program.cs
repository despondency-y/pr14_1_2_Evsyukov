using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt12_Evsyukov
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Write("Введите n: ");
                if (int.TryParse(Console.ReadLine(), out int n) && n > 0)
                {
                    Stack<int> numbers = new Stack<int>();
                    for (int i = 1; i < n+1; i++)
                    {
                        numbers.Push(i);
                    }
                    Console.WriteLine($"n = {numbers.Count}");
                    Console.WriteLine($"Размерность стека: {numbers.Count}");
                    Console.WriteLine($"Верхний элемент стека: {numbers.Peek()}");
                    Console.WriteLine($"Размерность стека: {numbers.Count}");
                    Console.Write("Содержимое стека: ");
                    foreach (var num in numbers)
                    {
                        Console.Write(num + " ");
                    }
                    numbers.Clear();
                    Console.WriteLine($"\nНовая размерность стека: {numbers.Count}");
                }
                else Console.WriteLine("n должна быть > 0.");             
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка: неверный формат данных");
            }
            

            Console.ReadLine();
        }
    }
}
