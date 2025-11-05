using System;

// Creativity: This version hides only words that are not already hidden
// and tracks the number of words hidden vs total words for better memorization feedback.

class Program
{
    static void Main()
    {
        var reference = new Reference("John", 3, 16);
        var scripture = new Scripture(reference, "For God so loved the world that he gave his only begotten Son.");

        while (true)
        {
            Console.Clear();
            Console.WriteLine(scripture.GetDisplayText());
            Console.WriteLine($"\nWords hidden: {scripture.HiddenWords}/{scripture.TotalWords}");
            Console.WriteLine("Press Enter to hide more words, or type 'quit' to exit.");

            string input = Console.ReadLine();
            if (input.ToLower() == "quit" || scripture.AllWordsHidden())
                break;

            scripture.HideRandomWords();
        }

        Console.WriteLine("\nAll words are hidden. Good job!");
    }
}
