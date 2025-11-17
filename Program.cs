using System;

// Делегат для математических операций
delegate int MathOperation(int a, int b);

class Program
{
    static void Main()
    {
        // Лямбды с несколькими параметрами (выраженческие)
        MathOperation add = (x, y) => x + y;
        MathOperation subtract = (x, y) => x - y;
        MathOperation multiply = (x, y) => x * y;

        // Блочная лямбда (с телом в {})
        MathOperation divide = (x, y) =>
        {
            if (y == 0) throw new DivideByZeroException();
            return x / y;
        };

        // Лямбда с одним параметром (для полноты)
        Func<int, int> square = x => x * x;

        // Демонстрация
        Console.WriteLine($"5 + 3 = {add(5, 3)}");
        Console.WriteLine($"10 - 4 = {subtract(10, 4)}");
        Console.WriteLine($"6 * 7 = {multiply(6, 7)}");
        Console.WriteLine($"100 / 5 = {divide(100, 5)}");
        Console.WriteLine($"7² = {square(7)}");
    }
}