using System.Text;

namespace TASK_3;

internal static class FileOperation3
{
    public static int[] GetRandIntArr(Random rnd)
    {
        int[] arr = new int[10000];

        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(10);
        }

        return arr;
    }

    public static void SaveNums(string path, int[] arr, Predicate<int> predicate)
    {
        using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

        int count = 0;

        foreach (int item in arr)
        {
            if (predicate(item))
            {
                sw.WriteLine(item);
                count++;
            }
        }

        Console.WriteLine($"Saved {count} element(s) to \"{path}\".");
    }

    public static void ReadStatistic(string path)
    {
        using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using StreamReader sr = new StreamReader(fs, Encoding.UTF8);

        int count = 0;
        int min = int.MaxValue;
        int max = int.MinValue;

        while (!sr.EndOfStream)
        {
            string line = sr.ReadLine() ?? throw new Exception("Invalid file.");

            if (!int.TryParse(line, out int value)) throw new Exception("Invalid number in file.");

            count++;

            if (value < min) min = value;

            if (value > max) max = value;
        }

        Console.WriteLine($"""
                            File: {path}
                            Count: {count}
                            Min: {(count == 0 ? "-" : min)}
                            Max: {(count == 0 ? "-" : max)}
                            """);
    }
}