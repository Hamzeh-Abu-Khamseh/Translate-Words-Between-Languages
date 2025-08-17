using System;


public class Program
{
    public static void Main()
    {
        Dictionary<string, string> Translator = new Dictionary<string, string>()
        {
            { "Hello", "Hola" },
            { "Goodbye", "Au Adiós" }         
        };

        Console.WriteLine("translation of 'Hello' is: " + Translator["Hello"]);
        Console.WriteLine("translation of 'Goodbye' is: " + Translator["Goodbye"]);
        Console.ReadKey();
    }
}