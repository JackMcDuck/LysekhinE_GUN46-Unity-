using System.Collections.Generic;
using System.Linq;
using static Primitives;

public class MoveFinder
{
    private Battlefield _field;

    public MoveFinder(Battlefield field)
    {
        _field = field;
    }

    private static readonly NeighbourType[] Diagonals =
    {
        NeighbourType.ForwardLeft, NeighbourType.ForwardRight,
        NeighbourType.BackwardLeft, NeighbourType.BackwardRight
    };
    public IEnumerable<Move> GetMoves(Unit unit)
    {
        var isKing = unit.Type == Primitives.UnitType.King;
        foreach(var dir in Diagonals)
        {
            var current = unit.Cell;
            while(_field.TryGet(current, dir, out var next))
            {
                if(next.Unit == null)
                {
                    if(isKing || IsForward(unit.Team, dir))
                    {
                        yield return new Move(unit, next, null);
                    }
                    if(!isKing) break;
                    current = next;
                    continue;
                }
                if(next.Unit.Team != unit.Team  
                    && _field.TryGet(next, dir, out var landing) && landing.Unit == null)
                {
                    yield return new Move(unit, landing, next.Unit);
                }
                break;
            }
        }
    }

    public List<Move> GetTurnMoves(IEnumerable<Unit> units)
    {
        var all = units.SelectMany(GetMoves).ToList();
        var attacks = all.Where(m => m.Captured != null).ToList();
        return attacks.Count > 0 ? attacks : all;
    }

    private static bool IsForward(Team team, NeighbourType dir) => team == Team.Player1
        ? dir is NeighbourType.ForwardLeft or NeighbourType.ForwardRight
        : dir is NeighbourType.BackwardLeft or NeighbourType.BackwardRight;
}