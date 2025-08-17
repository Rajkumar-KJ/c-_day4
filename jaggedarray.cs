using System;



class JaggedArrayExample
{
    public static void JaggedArray()
    {
        // 1. Declare jagged array (2 rows)
        int[][] jagged = new int[3][];

        // 2. Initialize each row separately
        jagged[0] = new int[] { 1, 2, 3 };           // Row 0 → 3 elements
        jagged[1] = new int[] { 4, 5 };              // Row 1 → 2 elements
        jagged[2] = new int[] { 6, 7, 8, 9 };        // Row 2 → 4 elements

        // 3. Printing using nested for loops
        Console.WriteLine("Printing with for loop:");
        for (int i = 0; i < jagged.Length; i++)
        {
            for (int j = 0; j < jagged[i].Length; j++)
            {
                Console.Write(jagged[i][j] + " ");
            }
            Console.WriteLine();
        }

        // 4. Printing using foreach
        Console.WriteLine("\nPrinting with foreach:");
        foreach (int[] row in jagged)
        {
            foreach (int val in row)
            {
                Console.Write(val + " ");
            }
            Console.WriteLine();
        }
    }
}

