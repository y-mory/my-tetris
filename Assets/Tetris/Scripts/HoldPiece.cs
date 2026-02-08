public class HoldPiece
{
    public TetrominoId? HeldId { get; private set; }
    public bool CanHold { get; private set; } = true;

    public void ResetHold()
    {
        CanHold = true;
    }

    public bool TryHold(TetrominoId current, out TetrominoId? swapped)
    {
        swapped = null;
        if (!CanHold) return false;

        if (HeldId == null)
        {
            HeldId = current;
            CanHold = false;
            return true;
        }

        swapped = HeldId;
        HeldId = current;
        CanHold = false;
        return true;
    }
}
