// using System;
// class Zadanie1 {
//   static void Main() {
//     Console.Write("Введите первое число: ");
//     int number1 = Convert.ToInt32(Console.ReadLine());
//     Console.Write("Введите второе число: ");
//     int number2 = Convert.ToInt32(Console.ReadLine());
    
//     if (number1 == number2) {
//         Console.WriteLine("Числа равны.");
//     }
//     else if (number1 > number2) {
//         Console.WriteLine("Первое число больше второго.");
//     }
//     else {
//         Console.WriteLine("Первое число меньше второго.");
//     }
//   }
// }

// using System;
// class Zadanie2 {
//   static void Main() {
//     Console.Write("Введите целое число m: ");
//     int m = Convert.ToInt32(Console.ReadLine());
//     Console.Write("Введите целое число n: ");
//     int n = Convert.ToInt32(Console.ReadLine());
    
//     if (m % n == 0) {
//             Console.WriteLine($"Результат деления: {m / n}");
//     }
//     else {
//             Console.WriteLine("m на n нацело не делится");
//     }
//   }
// }

using System;
class Zadanie3 {
  static void Main() {
        Console.Write("Введите трехзначное число: ");
        int number = int.Parse(Console.ReadLine());
        
        int firstDigit = number / 100;
        int secondDigit = (number / 10) % 10;
        int thirdDigit = number % 10;

        Console.Write("а) Первая или последняя: ");
        if (firstDigit > thirdDigit) {
            Console.WriteLine("Первая цифра больше последней");
        }
        else if (firstDigit < thirdDigit) {
            Console.WriteLine("Первая цифра меньше последней");
        }
        else {
            Console.WriteLine("Первая и последняя цифры равны");
        }

        Console.Write("б) Первая или вторая: ");
        if (firstDigit > secondDigit) {
              Console.WriteLine("Первая цифра больше второй");
        }
        else if (firstDigit < secondDigit) {
            Console.WriteLine("Первая цифра меньше второй");
        }
        else {
            Console.WriteLine("Первая и вторая цифры равны");
        }

        Console.Write("в) Вторая или последняя: ");
        if (secondDigit > thirdDigit) {
            Console.WriteLine("Вторая цифра больше последней");
        }
        else if (secondDigit < thirdDigit) {
            Console.WriteLine("Вторая цифра меньше последней");
        }
        else {
            Console.WriteLine("Вторая и последняя цифры равны ");
        }
    }
}