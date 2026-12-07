
public static class Snake
{
    public static void StartSnake()
    {
        int SegmentCounter = 0;
        List<Tail> tail_segments = new List<Tail>();
        ConsoleKey last_key = ConsoleKey.None;
        while (true)
        {

            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            
            if (
                (last_key == ConsoleKey.W && keyInfo.Key == ConsoleKey.S) ||
                (last_key == ConsoleKey.S && keyInfo.Key == ConsoleKey.W) ||
                (last_key == ConsoleKey.A && keyInfo.Key == ConsoleKey.D) ||
                (last_key == ConsoleKey.D && keyInfo.Key == ConsoleKey.A))
            {
                
                continue;
            }
            int CursorPositionBefore_W = Console.CursorLeft;
            int CursorPositionBefore_H = Console.CursorTop;
            if (keyInfo.Key == ConsoleKey.F)
            {
                SegmentCounter++;
            }
            

            Head.HeadMovement(keyInfo);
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
                Tail.TailSegmentMovement(tail_segments[i]);
                i++;
            }


            if (tail_segments.Count > SegmentCounter)
            {
                tail_segments.RemoveAt(tail_segments.Count - 1);
            }
            Console.SetCursorPosition(CursorPositionAfter_W, CursorPositionAfter_H);
            last_key = keyInfo.Key;
        }
    }



}