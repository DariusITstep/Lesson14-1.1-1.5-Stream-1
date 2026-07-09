using System.Text;

namespace TASK_2;

internal static class FileOperation2
{
    public static T[] CreateGenArr<T>(uint size) where T : IParsable<T>
    {
        T[] arr = new T[size];

        for (int i = 0; i < size; i++)
        {
            Console.Write($"Enter {i + 1} element: ");

            string input = Console.ReadLine() ?? throw new Exception("Input is null.");

            if (!T.TryParse(input, null, out T value)) throw new Exception("Cannot parse value.");

            arr[i] = value;
        }

        return arr;
    }

    public static void WriteArrIn<T>(string path, T[] arr)
    {
        using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);
        using StreamWriter sw = new StreamWriter(fs, Encoding.UTF8);

        foreach (T item in arr)
        {
            sw.WriteLine(item);
        }

        Console.WriteLine("Complete!");
    }

    public static T[] ReadArrWith<T>(string path) where T : IParsable<T>
    {
        List<T> list = new List<T>();

        using FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        using StreamReader sr = new StreamReader(fs, Encoding.UTF8);

        while (!sr.EndOfStream)
        {
            string line = sr.ReadLine() ?? throw new Exception("Invalid file!");

            if (!T.TryParse(line, null, out T value)) throw new Exception("Cannot parse value!");

            list.Add(value);
        }

        return list.ToArray();
    }
}