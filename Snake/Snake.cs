
public static class Snake
{
    public static void StartSnake()
    {
        int SegmentCounter = 0;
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
            int CursorPositionBefore_W = Console.CursorLeft;
            int CursorPositionBefore_H = Console.CursorTop;

            apple.PrintApple();
            Console.SetCursorPosition(CursorPositionBefore_W, CursorPositionBefore_H);
            if ((apple.applePosX == Console.CursorLeft - 2 && apple.applePosY == Console.CursorTop) ||
                (apple.applePosX + 1 == Console.CursorLeft - 2 && apple.applePosY == Console.CursorTop) ||
                (apple.applePosX == Console.CursorLeft - 1 && apple.applePosY == Console.CursorTop))
            {
                apple.CleanApple();
                Console.SetCursorPosition(CursorPositionBefore_W, CursorPositionBefore_H);
                apple = new Apple();
                SegmentCounter++;
            }


            Head.HeadMovement(last_key);

            
            int CursorPositionAfter_W = Console.CursorLeft;
            int CursorPositionAfter_H = Console.CursorTop;
            if (SegmentCounter > 0)
            {
                Tail segment = new Tail(CursorPositionBefore_W, CursorPositionBefore_H);
                tail_segments.Insert(0, segment);

            }
            int i = 0;
            if (SegmentCounter > 0)
            {
                Tail.TailSegmentCleaner(tail_segments[tail_segments.Count - 1]);

            }
            while (i < SegmentCounter)
            {   
                if (CursorPositionAfter_W == tail_segments[i].Segment_Pos_W && 
                    CursorPositionAfter_H == tail_segments[i].Segment_Pos_H)
                {
                    Cursor.SetCursorSettings();
                    Console.WriteLine("Глист умер");
                    return;
                    
                }
                Tail.TailSegmentMovement(tail_segments[i]);
                i++;
            }
            
            if (tail_segments.Count > SegmentCounter)
            {
                tail_segments.RemoveAt(tail_segments.Count - 1);
            }
            Console.SetCursorPosition(CursorPositionAfter_W, CursorPositionAfter_H);

            Thread.Sleep(125);
        }
    }



}