public readonly struct Move
{
    public readonly Unit Unit;
    public readonly Cell To;
    public readonly Unit Captured;

    public Move(Unit unit, Cell to, Unit captured) 
    {
        Unit = unit;
        To = to;
        Captured = captured;
    }

}