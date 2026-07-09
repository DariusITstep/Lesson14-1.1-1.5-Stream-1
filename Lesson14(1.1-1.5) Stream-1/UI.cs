using static TASK_1.FileOperation1;
using static TASK_2.FileOperation2;
using static TASK_3.FileOperation3;
using static TASK_4.FileOperation4;
using static TASK_5.FileOperation5;
using static System.Console;

namespace Lesson15_1._1_1._5__Stream_1;

internal class UI
{
    Random rnd = new Random();
    private Dictionary<char, Action> menu;

    public UI()
    {
        menu = new Dictionary<char, Action>
        {
            { '1', Task1 },
            { '2', Task2 },
            { '3', Task3 },
            { '4', Task4 },
            { '5', Task5 }
        };
    }

    public void StartUI()
    {        
        while (true)
        {
            Clear();
            WriteLine("SELECT TASK 1-5 OR 0 TO EXIT:");
            WriteLine("1 - Only FileStream use");
            WriteLine("2 - Generic + FileStream + Stream(Write/Read)");
            WriteLine("3 - Sort Even/Odd + Stream(Write/Read)");
            WriteLine("4 - Find operations in file + BinStream");
            WriteLine("5 - Count elements in file + BinStream");
            Write(">>> ");

            if (!char.TryParse(ReadLine(), out char choice))
            {
                WriteLine("Invalid input!");
                WriteLine("\nPress any key...");
                ReadKey();
                continue;
            }

            if (choice == '0') { break; }

            if (menu.ContainsKey(choice))
            {
                Clear();
                try
                {
                    menu[choice].Invoke();
                }
                catch (Exception ex)
                {
                    WriteLine($"Error: {ex.Message}");
                }
                WriteLine("\nPress any key...");
                ReadKey();
            }
            else
            {
                WriteLine("Invalid choice!");
                ReadKey();
            }
        }
    }

    private void Task1()
    {
        WriteLine("TASK 1: Only FileStream");

        FileWriter("TestFile1.txt");
        WriteLine($"Info in file: {FileReader("TestFile1.txt")}");
    }

    private void Task2()
    {
        WriteLine("TASK 2: Generic + FileStream + Stream(Write/Read)");

        string[] temp = CreateGenArr<string>(5);
        WriteArrIn("TestFile2.txt", temp);
        WriteLine($"Info in file: {string.Join(" ", ReadArrWith<string>("TestFile2.txt"))}");
    }

    private void Task3()
    {
        WriteLine("TASK 3: Sort Even/Odd + Stream(Write/Read)");

        int[] temp = GetRandIntArr(rnd);
        SaveNums("TestFileEven3.txt", temp, x => x % 2 == 0);
        SaveNums("TestFileOdd3.txt", temp, x => x % 2 != 0);
        ReadStatistic("TestFileEven3.txt");
        ReadStatistic("TestFileOdd3.txt");
    }

    private void Task4()
    {
        WriteLine("TASK 4: Find operations in file + BinStream");

        CreateAndWriteBin("TestFile4.bin");
        string word = GetValidStr();
        FindWordInFile("TestFile4.bin", word);
        FindCountWordInFile("TestFile4.bin", word);
        FindCountReverseWordInFile("TestFile4.bin", word);
    }

    private void Task5()
    {
        WriteLine("TASK 5: Count elements in file + BinStream");

        CreateAndWriteBin("TestFile5.bin");
        FileInfo("TestFile5.bin");
    }
}

