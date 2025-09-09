using System;
using System.Linq;

class Program
{
    static void Main()
    {
        var words = new[] { "hello", "world" };
        var characters = words.SelectMany(w => w.ToCharArray());

        foreach (var c in characters)  // use c instead of char
        {
            Console.WriteLine(c);
        }

        // Keep console window open until user presses Enter
        Console.ReadLine();
    }
}
