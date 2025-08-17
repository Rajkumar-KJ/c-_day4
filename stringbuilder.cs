using System;
using System.Text; // Required for StringBuilder

class StringBuilderExample
{
    public static void String_builder()
    {
        // Create a StringBuilder with an initial string
        StringBuilder sb = new StringBuilder("Hello");

        // Append text
        sb.Append(" World");
        Console.WriteLine("After Append: " + sb);

        string name = "Raj";

        // Append with formatting
        sb.AppendFormat("! Today is {0} {1}", DateTime.Now.DayOfWeek, name);
        Console.WriteLine("After AppendFormat: " + sb);

        // Insert text at index 6
        sb.Insert(6, "Beautiful ");
        Console.WriteLine("After Insert: " + sb);

        // Replace text
        sb.Replace("Beautiful", "Amazing");
        Console.WriteLine("After Replace: " + sb);

        // Remove characters (start index, length)
        sb.Remove(0, 6); // removes "Hello "
        Console.WriteLine("After Remove: " + sb);

        // Capacity & Length
        Console.WriteLine("Capacity: " + sb.Capacity);
        Console.WriteLine("Length: " + sb.Length);
    }
}

