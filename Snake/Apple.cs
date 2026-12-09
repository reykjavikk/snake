public class Apple
{
    public int ApplePosX { get; set; }
    public int ApplePosY { get; set; }

    public Apple()
    {
        ApplePosX = Random.Shared.Next(3, 48);
        ApplePosY = Random.Shared.Next(3, 24);
    }

    public void PrintApple()
    {
        Console.SetCursorPosition(ApplePosX, ApplePosY);
        Console.Write("$$");
    }

    public void CleanApple()
    {
        Console.SetCursorPosition(ApplePosX, ApplePosY);
        Console.Write("  ");
    }
}