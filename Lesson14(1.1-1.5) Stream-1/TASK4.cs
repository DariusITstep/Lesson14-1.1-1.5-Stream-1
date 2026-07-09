using System.Text;

namespace TASK_4;

internal static class FileOperation4
{
    public static void CreateAndWriteBin(string path)
    {
        using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using BinaryWriter bw = new BinaryWriter(fs, Encoding.UTF8);

        Console.Write("Enter any string: ");
        string? str = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(str)) throw new Exception("Wrong input!");

        bw.Write(str);
        Console.WriteLine("Complete!");
    }

    private static string[] GetWordsFromFile(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new Exception("Wrong file path!");
        if (!File.Exists(path)) throw new FileNotFoundException("File not found!");

        using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using BinaryReader br = new BinaryReader(fs, Encoding.UTF8);

        char[] separators = { ' ', '\n', '\r', '\t', ',', '.', ';', ':', '!', '?' };

        return br.ReadString().Split(separators, StringSplitOptions.RemoveEmptyEntries);
    }

    public static string GetValidStr()
    {
        Console.Write("Enter target word: ");
        string? temp = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(temp)) throw new ArgumentException("Wrotn word!");
        return temp;
    }
 
    public static void FindWordInFile(string path, string target)
    {
        if (string.IsNullOrWhiteSpace(target)) throw new ArgumentNullException("Wrong input word!");

        string[] words = GetWordsFromFile(path);
        uint count = 0;

        for (int i = 0; i < words.Length; i++)
        {
            if (words[i] == target)
            {
                count++;
                Console.WriteLine($"Found at position {i + 1}");
            }
        }

        if (count == 0)
        {
            Console.WriteLine("Word not found.");
        }
        else
        {
            Console.WriteLine($"Total occurrences: {count}");
        }
    }

    public static void FindCountWordInFile(string path, string target)
    {
        if (string.IsNullOrWhiteSpace(target)) throw new ArgumentNullException("Wrong input word!");
        string[] words = GetWordsFromFile(path);
        Console.WriteLine($"Word {target} count: {words.Count(x => x == target)}");
    }

    public static void FindCountReverseWordInFile(string path, string target)
    {
        if (string.IsNullOrWhiteSpace(target)) throw new ArgumentNullException("Wrong input word!");
        string[] words = GetWordsFromFile(path);        
        Console.WriteLine($"Word reverse {target} count: {words.Count(x => x == new string(target.Reverse().ToArray()))}");
    }
}