namespace TASK_1;

using System.Text;
using static System.Console;

internal static class FileOperation1
{
    public static void FileWriter(string path)
    {
        using FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None);

        Write("Enter any string: ");
        string? text = ReadLine();

        if (string.IsNullOrWhiteSpace(text)) throw new ArgumentException("String cannot be empty.");

        byte[] buffer = Encoding.UTF8.GetBytes(text);

        fs.Write(buffer, 0, buffer.Length);

        WriteLine("Operation complete!");
    }

    public static string FileReader(string path)
    {
        using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            byte[] buffer = new byte[(int)fs.Length];
            fs.ReadExactly(buffer);
            return Encoding.UTF8.GetString(buffer, 0, buffer.Length);
        }
    }    
}