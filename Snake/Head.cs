public static class Head
{
    public static void HeadMovement()
    {
        while(true)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(intercept: true);
           
            if(keyInfo.Key == ConsoleKey.W)
            {
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
                Console.Write("  ");
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop - 1);
                Console.Write("@@");
        
            }
            else if (keyInfo.Key == ConsoleKey.S)
            {
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
                Console.Write("  ");
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop + 1);
                Console.Write("@@");


            }
           
            else if (keyInfo.Key == ConsoleKey.A)
            {
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
                Console.Write("  ");
                Console.SetCursorPosition(Console.CursorLeft - 3, Console.CursorTop);
                Console.Write("@@");


            }
            else if (keyInfo.Key == ConsoleKey.D)
            {
                Console.SetCursorPosition(Console.CursorLeft - 2, Console.CursorTop);
                Console.Write("  ");
                Console.SetCursorPosition(Console.CursorLeft - 1, Console.CursorTop);
                Console.Write("@@");

            }

        }

    }
}