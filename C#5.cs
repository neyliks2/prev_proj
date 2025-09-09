using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Введите номер месяца (1-12):");
            int m = int.Parse(Console.ReadLine());
            
            Console.WriteLine("Введите число:");
            int n = int.Parse(Console.ReadLine());
            
            if (m < 1  m > 12  n < 1 || n > 31)
            {
                throw new ArgumentException("Некорректная дата");
            }
            
            // а) Дата предыдущего дня
            DateTime currentDate = new DateTime(2023, m, n); // Невисокосный год
            DateTime previousDate = currentDate.AddDays(-1);
            Console.WriteLine($"Предыдущий день: {previousDate.Day}.{previousDate.Month}");
            
            // б) Дата следующего дня
            DateTime nextDate = currentDate.AddDays(1);
            Console.WriteLine($"Следующий день: {nextDate.Day}.{nextDate.Month}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введено нечисловое значение");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
        catch (Exception)
        {
            Console.WriteLine("Ошибка: Некорректная дата");
        }
    }
}
// 2
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Введите x:");
            double x = double.Parse(Console.ReadLine());
            
            Console.WriteLine("Введите n (1 < n <= 10):");
            int n = int.Parse(Console.ReadLine());
            
            if (n <= 1 || n > 10)
            {
                throw new ArgumentException("n должно быть в диапазоне 1 < n <= 10");
            }
            
            double sum = 1.0; // Первый член ряда (при k=0)
            double term = 1.0;
            
            for (int k = 1; k <= n; k++)
            {
                term *= x / k;
                sum += term;
            }
            
            Console.WriteLine($"Сумма ряда: {sum:F6}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введено нечисловое значение");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("Введите натуральное число n:");
            int n = int.Parse(Console.ReadLine());
            
            if (n <= 0)
            {
                throw new ArgumentException("n должно быть натуральным числом");
            }
            
            Console.WriteLine("Введите вещественное число s:");
            double s = double.Parse(Console.ReadLine());
            
            Console.WriteLine($"Введите {n} вещественных чисел:");
            double product = 1.0;
            
            for (int i = 0; i < n; i++)
            {
                double num = double.Parse(Console.ReadLine());
                product *= num;
            }
            
            bool isGreater = product > s;
            Console.WriteLine($"Произведение чисел {(isGreater ? "больше" : "не больше")} s");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Введено нечисловое значение");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}