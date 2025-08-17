using System;

class OnedArray
{
    public static void Array_demo()
    {
        int[] marks;
        marks = new int[5];
        marks[0] = 80;
        marks[1] = 70;
        marks[2] = 60;
        marks[3] = 50;
        marks[4] = 40;

        foreach(int i in marks)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine("\n");

        int[] numbers = new int[5];
        numbers[0] = 1;
        numbers[1] = 2;
        numbers[2] = 3;
        numbers[3] = 4;
        numbers[4] = 5;

        foreach (int i in numbers)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine("\n");

        int[] array1 = new int[5] { 10, 20, 30, 40, 50 };

        foreach (int i in array1)
        {
            Console.Write(i + " ");
        }

        Console.WriteLine("\n");

        Console.WriteLine(numbers.Length);
        Console.WriteLine(numbers.Rank);

        Console.WriteLine(numbers.GetLength(0));
      
        Console.WriteLine(numbers.GetUpperBound(0));
        Console.WriteLine(numbers.GetLowerBound(0));
        Console.WriteLine(numbers.GetType());
        Console.WriteLine(numbers.GetType().Name);
        Console.WriteLine(numbers.GetType().FullName);
        Console.WriteLine(numbers.GetType().AssemblyQualifiedName);
        Console.WriteLine(numbers.GetType().IsArray);

  
        Array.Sort(numbers);
        Console.WriteLine("Sorted: " + string.Join(", ", numbers));

        Array.Reverse(numbers);
        Console.WriteLine("Reversed: " + string.Join(", ", numbers));

        //Array.Clear(numbers, 0, numbers.Length);
        //Console.WriteLine("Cleared: " + string.Join(", ", numbers));

        Array.Resize(ref numbers, 10);
        Console.WriteLine("Resized: " + string.Join(", ", numbers));

        int index = Array.IndexOf(numbers, 3);
        Console.WriteLine("Index of 3: " + index);

        numbers[5]= 6; // This line will cause an error because the array is not initialized with a size of 6
        numbers[6]= 7;
        numbers[7]= 6;
        numbers[8]= 9;
        numbers[9]= 7;

        Console.WriteLine("Updated Array: " + string.Join(", ", numbers));

        int val = Array.Find(numbers, n => n == 7);
        Console.WriteLine(val);

        int val1 = Array.FindLast(numbers, n => n == 7);
        Console.WriteLine(val1);

        int idx1= Array.FindLastIndex(numbers, n => n == 7);
        Console.WriteLine(idx1);

        int idx2 = Array.FindIndex(numbers, n => n == 7);
        Console.WriteLine(idx2);

        int[] evenNumbers = Array.FindAll(numbers, n => n % 2 == 0);
        Console.WriteLine("Even Numbers: " + string.Join(", ", evenNumbers));

        int[] copyArr = new int[5];
        Array.Copy(numbers, copyArr, 5);
        Console.WriteLine("Copied array: " + string.Join(", ", copyArr));





    }
}
