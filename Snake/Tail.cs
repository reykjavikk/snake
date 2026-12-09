public class Tail
{
    public int Segment_Pos_H { get; set; }
    public int Segment_Pos_W { get; set; }

    public Tail()
    {
        Segment_Pos_H = 0;
        Segment_Pos_W = 0;
    }

    public Tail(int Pos_W, int Pos_H)
    {
        Segment_Pos_H = Pos_H;
        Segment_Pos_W = Pos_W;
    }

    public void TailSegmentMovement()
    {
        Console.SetCursorPosition(Segment_Pos_W - 2, Segment_Pos_H);
        Console.Write("██");
    }

    public void TailSegmentCleaner()
    {
        Console.SetCursorPosition(Segment_Pos_W - 2, Segment_Pos_H);
        Console.Write("  ");
    }
}