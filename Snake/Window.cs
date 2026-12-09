using System.ComponentModel;
using System.Dynamic;

public static class Window
{
    public static void SetWindowSettings()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WindowWidth = 50;
        Console.WindowHeight = 26;

        string border = new string('\u26A3', Console.WindowWidth);
        string lateral_border = '\u26A3' + new string(' ', Console.WindowWidth - 2) + '\u26A3';

        Console.SetWindowSize(Console.WindowWidth, Console.WindowHeight);

        for (int i = 1; i <= Console.WindowHeight; i++)
        {
            if (i == 1 || i == Console.WindowHeight)
            {
                Console.WriteLine(border);
            }
            else
            {
                Console.WriteLine(lateral_border);
            }
        }
    }
}
