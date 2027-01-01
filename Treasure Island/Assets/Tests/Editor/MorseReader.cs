using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

/// <summary>Reads the Morse message of an 8 bit mono WAV file.</summary>
public static class MorseReader
{
    private const double LongestDot = .15, LongestGapInLetter = .3, WindowSeconds = .005;
    private const int Silence = 128, Loud = 8, HeaderBytes = 44;

    private static readonly Dictionary<string, char> Letters =
        (".- a -... b -.-. c -.. d . e ..-. f --. g .... h .. i .--- j -.- k .-.. l -- m -. n --- o .--. p --.- q .-. r " +
         "... s - t ..- u ...- v .-- w -..- x -.-- y --.. z ----- 0 .---- 1 ..--- 2 ...-- 3 ....- 4 ..... 5 -.... 6 --... 7 ---.. 8 ----. 9")
        .Split(' ').Select((part, index) => (part, index)).GroupBy(item => item.index / 2, item => item.part)
        .ToDictionary(pair => pair.First(), pair => pair.Last()[0]);

    public static string Read(string path)
    {
        byte[] file = File.ReadAllBytes(path);
        int window = (int)(BitConverter.ToInt32(file, 24) * WindowSeconds);
        StringBuilder word = new StringBuilder(), letter = new StringBuilder();
        bool wasSound = false;
        int length = 0;

        for (int start = HeaderBytes; start + window <= file.Length; start += window)
        {
            bool isSound = file.Skip(start).Take(window).Any(sample => Math.Abs(sample - Silence) > Loud);
            if (isSound == wasSound) { length++; continue; }

            double seconds = length * WindowSeconds;
            if (wasSound) letter.Append(seconds > LongestDot ? '-' : '.');
            else if (seconds > LongestGapInLetter) Finish(word, letter);
            wasSound = isSound;
            length = 1;
        }
        Finish(word, letter);
        return word.ToString();
    }

    private static void Finish(StringBuilder word, StringBuilder letter)
    {
        if (letter.Length > 0) word.Append(Letters[letter.ToString()]);
        letter.Clear();
    }
}
