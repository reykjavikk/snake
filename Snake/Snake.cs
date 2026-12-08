
public static class Snake
{
    public static void StartSnake()
    {
        int segmentCounter = 0;
        List<Tail> tail_segments = new List<Tail>();
        ConsoleKey last_key = ConsoleKey.None;
        ConsoleKeyInfo keyInfo = Console.ReadKey(true);
        Apple apple = new Apple();
        
        while (true)
        {
            if (Console.CursorTop == Console.WindowHeight - 1 || 
                Console.CursorLeft - 2 == Console.WindowLeft - 1 ||
                Console.CursorTop == 0 ||
                Console.CursorLeft - 3 == 0)
            {
                Cursor.SetCursorSettings();
                Console.WriteLine("Глист умер");
                break;
            }


            if (Console.KeyAvailable)
            {
                keyInfo = Console.ReadKey(true);
            }

            if (
                (last_key == ConsoleKey.W && keyInfo.Key == ConsoleKey.S) ||
                (last_key == ConsoleKey.S && keyInfo.Key == ConsoleKey.W) ||
                (last_key == ConsoleKey.A && keyInfo.Key == ConsoleKey.D) ||
                (last_key == ConsoleKey.D && keyInfo.Key == ConsoleKey.A))
            {

            }
            else
            {
                last_key = keyInfo.Key;
            }
            int cursorPositionBefore_W = Console.CursorLeft;
            int cursorPositionBefore_H = Console.CursorTop;

            apple.PrintApple();
            Console.SetCursorPosition(cursorPositionBefore_W, cursorPositionBefore_H);
            if ((apple.ApplePosX == Console.CursorLeft - 2 && apple.ApplePosY == Console.CursorTop) ||
                (apple.ApplePosX + 1 == Console.CursorLeft - 2 && apple.ApplePosY == Console.CursorTop) ||
                (apple.ApplePosX == Console.CursorLeft - 1 && apple.ApplePosY == Console.CursorTop))
            {
                apple.CleanApple();
                Console.SetCursorPosition(cursorPositionBefore_W, cursorPositionBefore_H);
                apple = new Apple();
                segmentCounter++;
            }


            Head.HeadMovement(last_key);

            
            int cursorPositionAfter_W = Console.CursorLeft;
            int cursorPositionAfter_H = Console.CursorTop;
            if (segmentCounter > 0)
            {
                Tail segment = new Tail(cursorPositionBefore_W, cursorPositionBefore_H);
                tail_segments.Insert(0, segment);

            }
            int i = 0;
            if (segmentCounter > 0)
            {
                Tail.TailSegmentCleaner(tail_segments[tail_segments.Count - 1]);

            }
            while (i < segmentCounter)
            {   
                if (cursorPositionAfter_W == tail_segments[i].Segment_Pos_W && 
                    cursorPositionAfter_H == tail_segments[i].Segment_Pos_H)
                {
                    Cursor.SetCursorSettings();
                    Console.WriteLine("Глист умер");
                    return;
                    
                }
                Tail.TailSegmentMovement(tail_segments[i]);
                i++;
            }
            
            if (tail_segments.Count > segmentCounter)
            {
                tail_segments.RemoveAt(tail_segments.Count - 1);
            }
            Console.SetCursorPosition(cursorPositionAfter_W, cursorPositionAfter_H);

            Thread.Sleep(125);
        }
    }



}