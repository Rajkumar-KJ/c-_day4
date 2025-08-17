using System;
using System.Collections.Generic;

class ListExample
{
    public static void List_demo()
    {
        // 1. Create a list of integers
        List<int> numbers = new List<int>();

        // 2. Add elements
        numbers.Add(10);
        numbers.Add(20);
        numbers.Add(30);

        // 3. Add multiple at once
        numbers.AddRange(new int[] { 40, 50 });

        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n");

        // 4. Insert at specific index
        numbers.Insert(2, 25); // Insert 25 at index 2

        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }

        Console.WriteLine("\n");

        // 5. Remove by value
        numbers.Remove(20);

        // 6. Remove by index
        numbers.RemoveAt(0); // Removes first element

        // 7. Check if a value exists
        Console.WriteLine("Contains 50? " + numbers.Contains(50));

        // 8. Access by index
        Console.WriteLine("Element at index 1: " + numbers[1]);

        // 9. Count elements
        Console.WriteLine("Total elements: " + numbers.Count);

        // 10. Loop through list
        Console.WriteLine("\nList Elements:");

        foreach (int num in numbers)
        {
            Console.Write(num + " ");
        }
    }
}
