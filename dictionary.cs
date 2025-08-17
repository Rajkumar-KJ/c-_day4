using System;
using System.Collections.Generic;

class DictionaryExample
{
    public static void Dictionary_demo()
    {
 
        Dictionary<int, string> students = new Dictionary<int, string>();

        students.Add(1, "Raj");
        students.Add(2, "Kumar");
        students.Add(3, "Priya");

        Console.WriteLine("Student with roll no 2: " + students[2]);


        students[3] = "Priya Sharma";

   
        Console.WriteLine("Contains key 4? " + students.ContainsKey(4));

        Console.WriteLine("Contains value 'Raj'? " + students.ContainsValue("Raj"));

 
        students.Remove(1);

 
        Console.WriteLine("\nAll Students:");
        foreach (KeyValuePair<int, string> kv in students)
        {
            Console.WriteLine("Roll No: " + kv.Key + ", Name: " + kv.Value);
        }


        Console.WriteLine("\nTotal students: " + students.Count);
    }
}
