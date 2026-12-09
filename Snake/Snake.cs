public class Snake
{
    public void StartSnake()
    {
        int segmentCounter = 0;
        var tailSegments = new List<Tail>();
        var lastKey = ConsoleKey.None;
        var keyInfo = Console.ReadKey(true);
        var apple = new Apple();
        var head = new Head();

        while (true)
        {

            if(CheckDethWalls())
            {
                PrintLooseMessage();
                return;
            }

            if (Console.KeyAvailable)
            {
                keyInfo = Console.ReadKey(true);
            }

            if (!CheckOppositeKey(lastKey, keyInfo.Key))
            {
                lastKey = keyInfo.Key;
            }

            int cursorPositionBefore_W = Console.CursorLeft;
            int cursorPositionBefore_H = Console.CursorTop;

            apple.PrintApple();
            Console.SetCursorPosition(cursorPositionBefore_W, cursorPositionBefore_H);

            if (CheckApple(apple))
            {
                apple.CleanApple();
                Console.SetCursorPosition(cursorPositionBefore_W, cursorPositionBefore_H);
                apple = new Apple();
                segmentCounter++;
            }

            head.HeadMovement(lastKey);

            int cursorPositionAfter_W = Console.CursorLeft;
            int cursorPositionAfter_H = Console.CursorTop;

            if (segmentCounter < 3)
            {
                var segment = new Tail(cursorPositionBefore_W, cursorPositionBefore_H);
                tailSegments.Insert(0, segment);
                segmentCounter++;
            }
            else if (segmentCounter > 0)
            {
                var segment = new Tail(cursorPositionBefore_W, cursorPositionBefore_H);
                tailSegments.Insert(0, segment);
            }

            int i = 0;

            if (segmentCounter > 0)
            {
                tailSegments[tailSegments.Count - 1].TailSegmentCleaner();

            }

            while (i < segmentCounter)
            {
                if (cursorPositionAfter_W == tailSegments[i].Segment_Pos_W &&
                    cursorPositionAfter_H == tailSegments[i].Segment_Pos_H)
                {
                    PrintLooseMessage();
                    return;
                }
                tailSegments[i].TailSegmentMovement();
                i++;
            }

            if (tailSegments.Count > segmentCounter)
            {
                tailSegments.RemoveAt(tailSegments.Count - 1);
            }

            Console.SetCursorPosition(cursorPositionAfter_W, cursorPositionAfter_H);

            Thread.Sleep(125);
        }
    }

    private bool CheckDethWalls() =>
        Console.CursorTop == Console.WindowHeight - 1 ||
        Console.CursorLeft - 2 == Console.WindowLeft - 1 ||
        Console.CursorTop == 0 ||
        Console.CursorLeft - 3 == 0;
        
    private bool CheckOppositeKey(ConsoleKey key, ConsoleKey keyInfo) =>
        (key == ConsoleKey.W && keyInfo == ConsoleKey.S) ||
        (key == ConsoleKey.S && keyInfo == ConsoleKey.W) ||
        (key == ConsoleKey.A && keyInfo == ConsoleKey.D) ||
        (key == ConsoleKey.D && keyInfo == ConsoleKey.A);

    private bool CheckApple(Apple apple) =>
        (apple.ApplePosX == Console.CursorLeft - 2 && apple.ApplePosY == Console.CursorTop) ||
        (apple.ApplePosX + 1 == Console.CursorLeft - 2 && apple.ApplePosY == Console.CursorTop) ||
        (apple.ApplePosX == Console.CursorLeft - 1 && apple.ApplePosY == Console.CursorTop);

    private void PrintLooseMessage()
    {
        Cursor.SetCursorSettings();
        Console.WriteLine("Глист умер");
    }
}