

public static class Head
{
    public static void HeadMovement(ConsoleKeyInfo key)
    {

        ConsoleKeyInfo keyInfo = key;
        
        if (keyInfo.Key == ConsoleKey.W || keyInfo.Key == ConsoleKey.F)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop - 1);
            Console.Write("##");

        }
        else if (keyInfo.Key == ConsoleKey.S)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop + 1);
            Console.Write("##");


        }

        else if (keyInfo.Key == ConsoleKey.A)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 4, Console.CursorTop);
            Console.Write("##");


        }
        else if (keyInfo.Key == ConsoleKey.D)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop);
            Console.Write("##");

        }



    }
}