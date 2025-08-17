using System;

class StringMethodsEg
{
    public static void String_methods()
    {
        string str = "Hello, World!";
        
        // Convert to uppercase
        string upperStr = str.ToUpper();
        Console.WriteLine("Uppercase: " + upperStr);
        
        // Convert to lowercase
        string lowerStr = str.ToLower();
        Console.WriteLine("Lowercase: " + lowerStr);
        
        // Check if the string contains a substring
        bool containsWorld = str.Contains("World");
        Console.WriteLine("Contains 'World': " + containsWorld);
        
        // Replace a substring
        string replacedStr = str.Replace("World", "C#");
        Console.WriteLine("Replaced: " + replacedStr);
        
        // Trim whitespace
        string trimmedStr = "   Hello, C#!   ".Trim();
        Console.WriteLine("Trimmed: '" + trimmedStr + "'");
    }
}