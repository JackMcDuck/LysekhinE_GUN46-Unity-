public static class Primitives
{
    public enum NeighbourType
    {
        Forward, ForwardRight, Right, BackwardRight,
        Backward, BackwardLeft, Left, ForwardLeft
    }

    public enum Team { Player1, Player2 }
    public enum UnitType { Man, King }        // шашка и дамка
    public enum GameStatus { Select, Move, Busy }
}