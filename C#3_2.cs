using System;

class Tasks3
{
    static void Main()
    {
        // Задача 1
        Console.WriteLine("Задача 1");
        try
        {
            Console.Write("Введите число a: ");
            double a = double.Parse(Console.ReadLine());

            // а) a^3 и a^10 за 4 операции
            double a2 = a * a;
            double a3 = a2 * a;
            double a5 = a3 * a2;
            double a10 = a5 * a5;
            Console.WriteLine($"a) a^3 = {a3}, a^10 = {a10}");

            // б) a^4 и a^20 за 5 операций
            a2 = a * a;
            double a4 = a2 * a2;
            double a8 = a4 * a4;
            double a16 = a8 * a8;
            double a20 = a16 * a4;
            Console.WriteLine($"б) a^4 = {a4}, a^20 = {a20}");

            // в) a^5 и a^13 за 5 операций
            a2 = a * a;
            a3 = a2 * a;
            a5 = a3 * a2;
            double a6 = a5 * a;
            double a13 = a6 * a6 * a;
            Console.WriteLine($"в) a^5 = {a5}, a^13 = {a13}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Введено не числовое значение");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Введено слишком большое число");
        }

        // Задача 2
        Console.WriteLine("Задача 2");
        try
        {
            Console.Write("Введите четырехзначное число: ");
            int number = int.Parse(Console.ReadLine());

            // Проверка на четырехзначность
            if (number < 1000 || number > 9999)
            {
                Console.WriteLine("Число должно быть четырехзначным");
            }
            else
            {
                int digit1 = number / 1000; // первая цифра
                int digit2 = (number / 100) % 10; // вторая цифра
                int digit3 = (number / 10) % 10; // третья цифра
                int digit4 = number % 10; // четвертая цифра

                // а) Сумма цифр
                int sum = digit1 + digit2 + digit3 + digit4;
                Console.WriteLine($"a) Сумма цифр: {sum}");

                // б) Произведение цифр
                int product = digit1 * digit2 * digit3 * digit4;
                Console.WriteLine($"б) Произведение цифр: {product}");
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("Введено не числовое значение");
        }
        catch (OverflowException)
        {
            Console.WriteLine("Введено слишком большое число");
        }

        // Задача 3
        Console.WriteLine("Задача 3");
        bool A = false, B = false, C = true;

        // а) (не А или не В) и не С
        bool resultA = (!A || !B) && !C;
        Console.WriteLine($"a) Результат: {resultA}");

        // б) (не А или не В) и (А или В)
        bool resultB = (!A || !B) && (A || B);
        Console.WriteLine($"б) Результат: {resultB}");

        // в) А и В или А и С или не С
        bool resultC = (A && B) || (A && C) || !C;
        Console.WriteLine($"в) Результат: {resultC}");

    }
}