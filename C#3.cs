using System;
class Program {
    static void Main() {
        //Задача 1
        Console.WriteLine("Задача 1");
        Console.Write("Введите число: ");
        double a = double.Parse(Console.ReadLine());

        // а) a^3 и a^10 за 4 операции
        double a2 = a * a;          // 1 операция
        double a3 = a2 * a;         // 2 операции
        double a5 = a3 * a2;        // 3 операции
        double a10 = a5 * a5;       // 4 операции
        Console.WriteLine($"a) a^3 = {a3}, a^10 = {a10}");

        // б) a^4 и a^20 за 5 операций
        a2 = a * a;                // 1 операция
        double a4 = a2 * a2;        // 2 операции
        double a8 = a4 * a4;        // 3 операции
        double a16 = a8 * a8;       // 4 операции
        double a20 = a16 * a4;      // 5 операций
        Console.WriteLine($"б) a^4 = {a4}, a^20 = {a20}");

        // в) a^5 и a^13 за 5 операций
        a2 = a * a;                // 1 операция
        a3 = a2 * a;                // 2 операции
        a5 = a3 * a2;               // 3 операции
        double a6 = a5 * a;         // 4 операции
        double a13 = a6 * a6 * a;    // 5 операций (a^12 * a = a^13)
        Console.WriteLine($"в) a^5 = {a5}, a^13 = {a13}");


        // Задача 2
        Console.WriteLine("Задача 2");
        Console.Write("Введите число: ");
        int number = int.Parse(Console.ReadLine());
        // а) Сумма цифр
        int digit1 = number / 1000; // первая цифра
        int digit2 = (number / 100) % 10; // вторая цифра
        int digit3 = (number / 10) % 10; // третья цифра
        int digit4 = number % 10; // четвертая цифра
        int sum = digit1 + digit2 + digit3 + digit4;
        Console.WriteLine($"a) Сумма цифр: {sum}");

        // б) Произведение цифр
        int product = digit1 * digit2 * digit3 * digit4;
        Console.WriteLine($"б) Произведение цифр: {product}");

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