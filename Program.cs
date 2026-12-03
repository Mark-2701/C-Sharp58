using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Console.WriteLine("=== ЗАВДАННЯ 1 ===");
        RunTask1();

        Console.WriteLine("\n=== ЗАВДАННЯ 2 ===");
        RunTask2();

        Console.WriteLine("\n=== ЗАВДАННЯ 3 ===");
        RunTask3();

        Console.WriteLine("\n=== ЗАВДАННЯ 4 ===");
        RunTask4();

    }

    static void RunTask1()
    {
        CultureInfo inv = CultureInfo.InvariantCulture;
        double[] A = new double[5];
        double[,] B = new double[3, 4];
        Random rand = new Random();

        Console.WriteLine("Введіть 5 дробових чисел для масиву A:");
        for (int i = 0; i < A.Length; i++)
        {
            Console.Write($"A[{i}] = ");
            while (!double.TryParse(Console.ReadLine()?.Replace(',', '.'), NumberStyles.Any, inv, out A[i]))
            {
                Console.Write($"Некоректне число. Повторіть ввід A[{i}] = ");
            }
        }

        for (int r = 0; r < B.GetLength(0); r++)
        {
            for (int c = 0; c < B.GetLength(1); c++)
            {
                B[r, c] = Math.Round(rand.NextDouble() * 20.0 - 10.0, 2);
            }
        }

        Console.WriteLine("\nМасив A:");
        Console.WriteLine(string.Join("  ", A));

        Console.WriteLine("\nМасив B (матриця 3x4):");
        for (int r = 0; r < B.GetLength(0); r++)
        {
            for (int c = 0; c < B.GetLength(1); c++)
            {
                Console.Write($"{B[r, c],8:F2}");
            }
            Console.WriteLine();
        }

        double max = A[0];
        double min = A[0];
        double totalSum = 0;
        double totalProduct = 1;

        foreach (double x in A)
        {
            if (x > max) max = x;
            if (x < min) min = x;
            totalSum += x;
            totalProduct *= x;
        }

        for (int r = 0; r < B.GetLength(0); r++)
        {
            for (int c = 0; c < B.GetLength(1); c++)
            {
                double val = B[r, c];
                if (val > max) max = val;
                if (val < min) min = val;
                totalSum += val;
                totalProduct *= val;
            }
        }

        double evenSumA = 0;
        foreach (double x in A)
        {
            if (Math.Abs(x % 2) < 1e-9)
            {
                evenSumA += x;
            }
        }

        double oddColsSumB = 0;
        for (int r = 0; r < B.GetLength(0); r++)
        {
            for (int c = 0; c < B.GetLength(1); c++)
            {
                int colNumber = c + 1;
                if (colNumber % 2 != 0)
                {
                    oddColsSumB += B[r, c];
                }
            }
        }

        Console.WriteLine("\n--- Результати ---");
        Console.WriteLine($"Загальний максимум: {max:F2}");
        Console.WriteLine($"Загальний мінімум: {min:F2}");
        Console.WriteLine($"Загальна сума: {totalSum:F2}");
        Console.WriteLine($"Загальний добуток: {totalProduct:F4}");
        Console.WriteLine($"Сума парних елементів масиву A: {evenSumA:F2}");
        Console.WriteLine($"Сума непарних стовпців (1-й і 3-й) масиву B: {oddColsSumB:F2}");
    }

    static void RunTask2()
    {
        const int rows = 5;
        const int cols = 5;
        int[,] grid = new int[rows, cols];
        Random rand = new Random();

        int minVal = int.MaxValue, maxVal = int.MinValue;
        int minIdx = 0, maxIdx = 0;

        Console.WriteLine("Масив 5x5 [-100..100]:");
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                int val = rand.Next(-100, 101);
                grid[r, c] = val;
                Console.Write($"{val,5}");

                int flatIndex = r * cols + c;
                if (val < minVal)
                {
                    minVal = val;
                    minIdx = flatIndex;
                }
                if (val > maxVal)
                {
                    maxVal = val;
                    maxIdx = flatIndex;
                }
            }
            Console.WriteLine();
        }

        int start = Math.Min(minIdx, maxIdx);
        int end = Math.Max(minIdx, maxIdx);

        long sumBetween = 0;
        for (int idx = start + 1; idx < end; idx++)
        {
            int r = idx / cols;
            int c = idx % cols;
            sumBetween += grid[r, c];
        }

        Console.WriteLine($"\nМінімум: {minVal} (позиція [{minIdx / cols}, {minIdx % cols}])");
        Console.WriteLine($"Максимум: {maxVal} (позиція [{maxIdx / cols}, {maxIdx % cols}])");
        Console.WriteLine($"Сума елементів між ними: {sumBetween}");
    }

    private const string LatLower = "abcdefghijklmnopqrstuvwxyz";
    private const string LatUpper = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string UkrLower = "абвгґдеєжзиіїйклмнопрстуфхцчшщьюя";
    private const string UkrUpper = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";

    static string? ShiftInAlphabet(char ch, string alphabet, int shift)
    {
        int idx = alphabet.IndexOf(ch);
        if (idx < 0) return null;
        int len = alphabet.Length;
        int newIdx = ((idx + shift) % len + len) % len;
        return alphabet[newIdx].ToString();
    }

    static string CaesarEncrypt(string text, int shift)
    {
        var result = new StringBuilder(text.Length);
        foreach (char ch in text)
        {
            string shifted = ShiftInAlphabet(ch, LatLower, shift) ??
                             ShiftInAlphabet(ch, LatUpper, shift) ??
                             ShiftInAlphabet(ch, UkrLower, shift) ??
                             ShiftInAlphabet(ch, UkrUpper, shift) ??
                             ch.ToString();
            result.Append(shifted);
        }
        return result.ToString();
    }

    static string CaesarDecrypt(string cipherText, int shift)
    {
        return CaesarEncrypt(cipherText, -shift);
    }

    static void RunTask3()
    {
        Console.Write("Введіть рядок: ");
        string input = Console.ReadLine() ?? string.Empty;

        Console.Write("Введіть зсув (ціле число, наприклад 3): ");
        if (!int.TryParse(Console.ReadLine(), out int shift))
        {
            Console.WriteLine("Некоректний зсув.");
            return;
        }

        string encrypted = CaesarEncrypt(input, shift);
        string decrypted = CaesarDecrypt(encrypted, shift);

        Console.WriteLine($"Зашифрований текст: {encrypted}");
        Console.WriteLine($"Розшифрований текст: {decrypted}");
    }

    static double[,] ReadMatrix(string name)
    {
        CultureInfo inv = CultureInfo.InvariantCulture;
        Console.Write($"Кількість рядків матриці {name}: ");
        int rows = int.Parse(Console.ReadLine()!);
        Console.Write($"Кількість стовпців матриці {name}: ");
        int cols = int.Parse(Console.ReadLine()!);

        double[,] m = new double[rows, cols];
        Console.WriteLine($"Введіть елементи матриці {name} по рядках (через пробіл):");
        for (int r = 0; r < rows; r++)
        {
            while (true)
            {
                Console.Write($"Рядок {r + 1}: ");
                var parts = (Console.ReadLine() ?? "").Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == cols && Array.TrueForAll(parts, p => double.TryParse(p.Replace(',', '.'), NumberStyles.Any, inv, out _)))
                {
                    for (int c = 0; c < cols; c++)
                        m[r, c] = double.Parse(parts[c].Replace(',', '.'), NumberStyles.Any, inv);
                    break;
                }
                Console.WriteLine($"Потрібно ввести рівно {cols} чисел.");
            }
        }
        return m;
    }

    static void PrintMatrix(string title, double[,] m)
    {
        Console.WriteLine($"\n{title}:");
        for (int r = 0; r < m.GetLength(0); r++)
        {
            for (int c = 0; c < m.GetLength(1); c++)
                Console.Write($"{m[r, c],8:G4}");
            Console.WriteLine();
        }
    }

    static double[,] MultiplyByScalar(double[,] a, double k)
    {
        int rCount = a.GetLength(0), cCount = a.GetLength(1);
        double[,] res = new double[rCount, cCount];
        for (int r = 0; r < rCount; r++)
            for (int c = 0; c < cCount; c++)
                res[r, c] = a[r, c] * k;
        return res;
    }

    static double[,] AddMatrices(double[,] a, double[,] b)
    {
        int rCount = a.GetLength(0), cCount = a.GetLength(1);
        if (rCount != b.GetLength(0) || cCount != b.GetLength(1))
            throw new InvalidOperationException("Для додавання матриці повинні мати однакові розміри.");

        double[,] res = new double[rCount, cCount];
        for (int r = 0; r < rCount; r++)
            for (int c = 0; c < cCount; c++)
                res[r, c] = a[r, c] + b[r, c];
        return res;
    }

    static double[,] MultiplyMatrices(double[,] a, double[,] b)
    {
        int m = a.GetLength(0);
        int kCommon = a.GetLength(1);
        int n = b.GetLength(1);

        if (kCommon != b.GetLength(0))
            throw new InvalidOperationException("Кількість стовпців першої матриці має дорівнювати кількості рядків другої.");

        double[,] res = new double[m, n];
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                double sum = 0;
                for (int k = 0; k < kCommon; k++)
                    sum += a[i, k] * b[k, j];
                res[i, j] = sum;
            }
        }
        return res;
    }

    static void RunTask4()
    {
        Console.WriteLine("Оберіть операцію:\n1 - Множення матриці на число\n2 - Додавання матриць\n3 - Добуток матриць");
        Console.Write("Ваш вибір: ");
        string choice = (Console.ReadLine() ?? "").Trim();

        try
        {
            switch (choice)
            {
                case "1":
                    var m1 = ReadMatrix("A");
                    Console.Write("Введіть число: ");
                    double k = double.Parse(Console.ReadLine()!.Replace(',', '.'), CultureInfo.InvariantCulture);
                    PrintMatrix("Результат (A * k)", MultiplyByScalar(m1, k));
                    break;
                case "2":
                    var aAdd = ReadMatrix("A");
                    var bAdd = ReadMatrix("B");
                    PrintMatrix("Результат (A + B)", AddMatrices(aAdd, bAdd));
                    break;
                case "3":
                    var aMul = ReadMatrix("A");
                    var bMul = ReadMatrix("B");
                    PrintMatrix("Результат (A * B)", MultiplyMatrices(aMul, bMul));
                    break;
                default:
                    Console.WriteLine("Невідома операція.");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка: {ex.Message}");
        }
    }

}

