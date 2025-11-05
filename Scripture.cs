using System;
using System.Collections.Generic;
using System.Linq;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;

    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = text.Split(' ')
                     .Select(word => new Word(word))
                     .ToList();
    }

    public void HideRandomWords(int numberToHide = 3)
    {
        var random = new Random();
        var unhiddenWords = _words.Where(w => !w.IsHidden).ToList();

        for (int i = 0; i < numberToHide && unhiddenWords.Count > 0; i++)
        {
            int index = random.Next(unhiddenWords.Count);
            unhiddenWords[index].Hide();
            unhiddenWords.RemoveAt(index); // prevent hiding the same word twice
        }
    }

    public string GetDisplayText()
    {
        return _reference.GetDisplayText() + " " + string.Join(" ", _words.Select(w => w.GetDisplayText()));
    }

    public bool AllWordsHidden()
    {
        return _words.All(w => w.IsHidden);
    }

    public int TotalWords => _words.Count;

    public int HiddenWords => _words.Count(w => w.IsHidden);
}
