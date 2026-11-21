using System;

namespace ScriptureMemorizer
{

class Program
{
    static void Main(string[] args)
    {
        Reference reference = new Reference("Proverbs", 3, 5, 6);

        string text = "Trust the Lord with your whole heart and lean not in your own understanding; acknowledge your pathin all ways and it will be made straight.";
        Scripture scripture = new Scripture(reference, text);

        string userInput = "";

        while (userInput.ToLower() != "quit" && !scripture.IsCompletelyHidden())
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();
            Console.Write("Press enter to continue or type 'quit' to finish: ");

            userInput = Console.ReadLine();
            if (userInput.ToLower() != "quit")
            {
                scripture.HideRandomWords(3);
            }
        }
        if (scripture.IsCompletelyHidden())
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine();
            Console.WriteLine("All words are hidden. Well done!");
        }
    }
}
}