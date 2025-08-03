using System;
using System.Collections.Generic;

public class CharCounter
{
    public static void Main(string[] args)
    {
        Console.Write("Matn kiriting:");
        string text = Console.ReadLine();
        Dictionary<char, int> charCounts = new Dictionary<char, int>();

        foreach (char c in text)
        {
            if (charCounts.ContainsKey(c))
            {
                charCounts[c]++;
            }
            else
            {
                charCounts[c] = 1;
            }
        }

        foreach (KeyValuePair<char, int> entry in charCounts)
        {
            Console.WriteLine("char '{0}': {1} martta", entry.Key, entry.Value);
        }
    }
}