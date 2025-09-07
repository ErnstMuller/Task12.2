using System;


class Program
{
    static void Main()
    {
        Console.Write("Введите количество строк m (5-20): ");
        int m = int.Parse(Console.ReadLine());
        Console.Write("Введите количество столбцов n (5-20): ");
        int n = int.Parse(Console.ReadLine());

        int[,] array = new int[m, n];
        Random random = new Random();
        for (int i = 0; i < m; i++)
        {
            for (int j = 0; j < n; j++)
            {
                array[i, j] = random.Next(0, 100);
            }
        }

        Console.WriteLine("\nСгенерированный массив:");
        PrintArray(array);

        Console.WriteLine("\nСуммы квадратов элементов по строкам:");
        int[] sumsOfSquares = CalculateSumsOfSquares(array);

        for (int i = 0; i < sumsOfSquares.Length; i++)
        {
            Console.WriteLine($"Строка {i}: {sumsOfSquares[i]}");
        }
    }

    static void PrintArray(int[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{array[i, j],3} ");
            }
            Console.WriteLine();
        }
    }

    static int[] CalculateSumsOfSquares(int[,] array)
    {
        int rows = array.GetLength(0);
        int cols = array.GetLength(1);
        int[] result = new int[rows];

        for (int i = 0; i < rows; i++)
        {
            int sum = 0;
            for (int j = 0; j < cols; j++)
            {
                sum += array[i, j] * array[i, j];
            }
            result[i] = sum;
        }

        return result;
    }
}