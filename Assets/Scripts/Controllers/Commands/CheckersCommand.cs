using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Primitives;

public class CheckersCommand : IGameplayCommand
{
    private readonly Battlefield _field;
    private readonly CellPaletteSettings _palette;

    private List<Move> _moves;
    private Unit _unit;
    private Cell _target;

    public CheckersCommand(Battlefield field, CellPaletteSettings palette)
    {
        _field = field;
        _palette = palette;
    }

    public void Begin(List<Move> moves)
    {
        _moves = moves;
        _unit = OnlyAttacker();
        _target = null;
        Redraw();
    }


    public void Interact(Cell cell)
    {
        if(cell.Unit != null)
        {
            if(_moves.Any(m => m.Unit == cell.Unit))
            {
                _unit = cell.Unit;
                _target = null;
            }
        }
        else if(_moves.Any(m => m.Unit == _unit && m.To == cell))
        {
            _target = cell;
        }
        else
        {
            var attacks = _moves.Where(m => m.To == cell && m.Captured != null).ToList();
            if(attacks.Count == 1)
            {
                _unit = attacks[0].Unit;
                _target = cell;
            }
        }
        Redraw();
    }

    public void Cancel()
    {
        _target = null;
        _unit = OnlyAttacker();

        foreach(var cell in _field.Cells) cell.ResetFocus();

        Redraw();
    }

    public bool TryConfirm(out Move move)
    {
        move = _moves.FirstOrDefault(m => m.Unit == _unit && m.To == _target);
        return move.Unit != null;
    }

    private Unit OnlyAttacker()
    {
        var units = _moves.Where(m => m.Captured != null)
            .Select(m => m.Unit)
            .Distinct()
            .ToList();
        return units.Count == 1 ? units[0] : null;
    }
    private void Redraw()
    {
        foreach (var cell in _field.Cells)
        {
            cell.ResetSelect();   
        }

        if(Status == GameStatus.Move)
        {
            var mustAttack = _moves.Any(m => m.Unit == _unit && m.Captured != null);

            _unit.Cell.SetSelect(mustAttack ? _palette.AttackingCell : _palette.SelectCell);

            if(_target != null)
            {
                _target.SetSelect(_palette.SelectCell);
                return;
            }

            foreach (var m in _moves.Where(m => m.Unit == _unit))
            {
                m.To.SetSelect(m.Captured == null
                    ? _palette.MoveCell
                    : _palette.CellToAttack);
            }

            return;

        }
        foreach (var m in _moves.Where(m => m.Captured != null))
        {
            m.Unit.Cell.SetSelect(_palette.AttackingCell);
            m.To.SetSelect(_palette.CellToAttack);
        }
    }

    public GameStatus Status =>
        _moves.Count == 0 ? GameStatus.Busy
        : _unit == null ? GameStatus.Select
        : GameStatus.Move;
}
