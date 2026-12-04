using System.ComponentModel;
using System.Dynamic;

public static class Window
{
    public static void SetWindowSettings(){
        Console.WindowWidth = 50;
        Console.WindowHeight = 25;
        string border = new string('-', Console.WindowWidth);
        string lateral_border = '-' + new string(' ', Console.WindowWidth - 2) + '-';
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
