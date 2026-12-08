public static class Cursor
{

    public static void SetCursorSettings()
    {
        int centerH = Console.WindowHeight / 2;
        int centerW = Console.WindowWidth / 2;
        Console.SetCursorPosition(centerW, centerH);
        Console.CursorVisible = true;
    }

}