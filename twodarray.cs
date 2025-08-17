using System;

class TwoDarray
{
       public static void Array_demo()
    {
        int[,] matrix = new int[3, 3]
        {
            { 1, 2, 3 },
            { 4, 5, 6 },
            { 7, 8, 9 }
        };
        Console.WriteLine("2D Array:");

        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }

        foreach(int i in matrix)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine("\nLength of the array: " + matrix.Length);
        Console.WriteLine("Rank of the array: " + matrix.Rank);
        Console.WriteLine("GetLength(0): " + matrix.GetLength(0));
        Console.WriteLine("GetLength(1): " + matrix.GetLength(1));
        Console.WriteLine("GetUpperBound(0): " + matrix.GetUpperBound(0));
        Console.WriteLine("GetLowerBound(0): " + matrix.GetLowerBound(0));
        Console.WriteLine("GetType: " + matrix.GetType());
        Console.WriteLine("IsArray: " + matrix.GetType().IsArray);
    }
}
