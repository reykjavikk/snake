

public static class Head
{
    public static void HeadMovement(ConsoleKey key)
    {

        ConsoleKey keyInfo = key;
        
        if (keyInfo == ConsoleKey.W)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop - 1);
            Console.Write("##");

        }
        else if (keyInfo == ConsoleKey.S)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop + 1);
            Console.Write("##");


        }

        else if (keyInfo == ConsoleKey.A)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft - 4, Console.CursorTop);
            Console.Write("##");


        }
        else if (keyInfo == ConsoleKey.D)
        {
            Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
            Console.Write("  ");
            Console.SetCursorPosition(Console.CursorLeft, Console.CursorTop);
            Console.Write("##");

        }



    }
}