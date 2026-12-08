public class Apple
{
    public int applePosX { get; set; }
    public int applePosY { get; set; }
    public Apple()
    {
        applePosX = Random.Shared.Next(3, 48);
        applePosY = Random.Shared.Next(3, 24);
    }
    public void PrintApple()
    {
        Console.SetCursorPosition(applePosX, applePosY);
        Console.Write("$$");
    }
    public void CleanApple()
    {
        Console.SetCursorPosition(applePosX, applePosY);
        Console.Write("  ");
    }
}