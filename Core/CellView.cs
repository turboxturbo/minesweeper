namespace ClassLibrary1;


public sealed class CellView
{
    public bool IsOpen { get; }
    public bool IsFlagged { get; }
    public int? MinesAround { get; }
    public bool IsMineVisible { get; }

    public CellView(
        bool isOpen,
        bool isFlagged,
        int? minesAround,
        bool isMineVisible)
    {
        IsOpen = isOpen;
        IsFlagged = isFlagged;
        MinesAround = minesAround;
        IsMineVisible = isMineVisible;
    }
}