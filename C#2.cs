using System;

class I510 {
    static void Main() {
        try {
            Console.Write("Введите номер месяца: ");
            int m = int.Parse(Console.ReadLine());
            
            Console.Write("Введите число: ");
            int n = int.Parse(Console.ReadLine());
            
            if (m < 1 || m > 12 || n < 1 || n > 31) {
                throw new ArgumentException("Некорректная дата!");
            }
            
            // предыдущий день
            DateTime currentDate = new DateTime(2025, m, n);
            DateTime previousDate = currentDate.AddDays(-1);
            Console.WriteLine($"Предыдущий день: {previousDate.Day}.{previousDate.Month}");
            
            // следующий день
            DateTime nextDate = currentDate.AddDays(1);
            Console.WriteLine($"Следующий день: {nextDate.Day}.{nextDate.Month}");
        }
        catch (FormatException) {
            Console.WriteLine("Некорректное значение!");
        }
        catch (Exception) {
            Console.WriteLine("Некорректная дата!");
        }
    }
}

using System;

class С510 {
    static void Main() {
        try {
            Console.Write("Введите x: ");
            double x = double.Parse(Console.ReadLine());
            
            Console.Write("Введите n (от 1 до 10): ");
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
        catch (FormatException) {
            Console.WriteLine("Некорректное значение!");
        }
    }
}

using System;

class Z410 {
    static void Main() {
        try {
            Console.Write("Введите натуральное число n: ");
            int n = int.Parse(Console.ReadLine());
            
            if (n <= 0) {
                throw new ArgumentException("n должно быть натуральным числом");
            }
            
            Console.Write("Введите вещественное число s: ");
            double s = double.Parse(Console.ReadLine());
            
            Console.Write($"Введите {n} вещественных чисел: ");
            double product = 1.0;
            
            for (int i = 0; i < n; i++) {
                double num = double.Parse(Console.ReadLine());
                product *= num;
            }
            
            bool isGreater = product > s;
            Console.WriteLine($"Произведение чисел {(isGreater ? "больше" : "не больше")} s");
        }
        catch (FormatException) {
            Console.WriteLine("Ошибка: Введено нечисловое значение");
        }
    }
}