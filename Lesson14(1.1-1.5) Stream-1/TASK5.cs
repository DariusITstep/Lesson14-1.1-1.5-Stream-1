using System.Text;

namespace TASK_5;

internal static class FileOperation5
{
    private static string GetVowels() { return "AEIOUYaeiouy"; } 

    private static string GetConsonants() { return "BCDFGHJKLMNPQRSTVWXZbcdfghjklmnpqrstvwxz"; }

    public static void FileInfo(string path)
    {
        using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using BinaryReader br = new BinaryReader(fs, Encoding.UTF8);

        string temp = br.ReadString();

        uint sentences = 0;
        uint smallletters = 0;
        uint bigletters = 0;
        uint vowels = 0;
        uint consonants = 0;
        uint digits = 0;

        foreach (char c in temp)
        {
            if (c == '.' || c == '!' || c == '?') sentences++;
            if (char.IsLetter(c))
            {
                if (c == char.ToLower(c)) smallletters++;
                else bigletters++;
            }
            if (GetVowels().Contains(c)) vowels++;
            if (GetConsonants().Contains(c)) consonants++;
            if (char.IsDigit(c)) digits++;
        }

        Console.WriteLine($"""
        File {path} info: 
        Sentences: {sentences}
        Smallletters: {smallletters}
        Bigllletters: {bigletters}
        Vowels: {vowels}
        Consonants: {consonants}
        Digits: {digits}
        """);
    }
    
}