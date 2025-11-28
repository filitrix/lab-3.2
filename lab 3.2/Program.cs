using System;

public class ArctanApproximation
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Введите X (|X| < 1) и N (> 0) через пробел:");
        string[] input = Console.ReadLine().Split();

        if (input.Length != 2 || !double.TryParse(input[0], out double x) || !int.TryParse(input[1], out int n) || Math.Abs(x) >= 1 || n <= 0)
        {
            Console.WriteLine("Ошибка: Некорректный ввод.");
            return;
        }

        Console.WriteLine($"arctg({x}) ≈ {ApproximateArctan(x, n)}");
    }

    static double ApproximateArctan(double x, int n)
    {
        double result = 0;
        for (int i = 0; i <= n; i++)
            result += Math.Pow(-1, i) * Math.Pow(x, 2 * i + 1) / (2 * i + 1);
        return result;
    }
}
