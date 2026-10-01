namespace ClassLibrary1;

internal sealed class Cell
{
    public bool IsOpen { get; set; }
    public bool IsFlagged  { get; set; }
    public bool IsMine { get; set; }
    public int MinesAround  { get; set; }
}