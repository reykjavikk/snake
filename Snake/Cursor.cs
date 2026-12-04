public static class Cursor
{
    
    public static void SetCursorSettings()
    {
        int CenterH = Console.WindowHeight / 2;
        int CenterW = Console.WindowWidth / 2;
        Console.SetCursorPosition(CenterW, CenterH);
        Console.CursorVisible = true;
        

    }

}