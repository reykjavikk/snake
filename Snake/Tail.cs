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
    public static void TailSegmentMovement(Tail seg)
    {

        int pos_h = seg.Segment_Pos_H;
        int pos_w = seg.Segment_Pos_W;
        Console.SetCursorPosition(pos_w - 2, pos_h);
        Console.Write("██");

    }
    public static void TailSegmentCleaner(Tail seg)
    {
        int pos_h = seg.Segment_Pos_H;
        int pos_w = seg.Segment_Pos_W;
        Console.SetCursorPosition(pos_w - 2, pos_h);
        Console.Write("  ");
    }
}