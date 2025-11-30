using System;

namespace NumberComparison
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Сравнение двух чисел ===");

            while (true)
            {
                // Ввод первого числа
                Console.Write("Введите первое число: ");
                if (!double.TryParse(Console.ReadLine(), out double num1))
                {
                    Console.WriteLine("Ошибка: введено некорректное число.");
                    continue;
                }

                // Ввод второго числа
                Console.Write("Введите второе число: ");
                if (!double.TryParse(Console.ReadLine(), out double num2))
                {
                    Console.WriteLine("Ошибка: введено некорректное число.");
                    continue;
                }

                // Сравнение чисел
                if (num1 == num2)
                {
                    Console.WriteLine($"Числа равны: {num1} = {num2}");
                }
                else if (num1 > num2)
                {
                    Console.WriteLine($"Первое число больше: {num1} > {num2}");
                }
                else
                {
                    Console.WriteLine($"Второе число больше: {num2} > {num1}");
                }

                // Запрос действия
                Console.WriteLine();
                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 — Сравнить ещё раз");
                Console.WriteLine("0 — Завершить программу");
                Console.Write("Ваш выбор: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        Console.WriteLine(); // пустая строка для разделения итераций
                        continue;
                    case "0":
                        Console.WriteLine("Программа завершена.");
                        break;
                    default:
                        Console.WriteLine("Некорректный ввод. Программа завершена.");
                        break;
                }

                break; // выход из цикла при любом выборе, кроме "1"
            }

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}