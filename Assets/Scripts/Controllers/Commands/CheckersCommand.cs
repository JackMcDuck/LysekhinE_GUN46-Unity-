using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CheckersCommand : IGameplayCommand
{
    private readonly Battlefield _field;
    private readonly Material _selected;
    private readonly Material _available;

    private List<Move> _moves;
    private Unit _unit;
    private Cell _target;

    public CheckersCommand(Battlefield field, Material selected, Material available)
    {
        _field = field;
        _selected = selected;
        _available = available;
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

        if(_unit == null)
        {
            foreach (var m in _moves)
            {
                if(m.Captured == null) continue;

                m.Unit.Cell.SetSelect(_selected);
                m.To.SetSelect(_available);
            }
            return;
        }

        _unit.Cell.SetSelect(_selected);

        if(_target != null)
        {
            _target.SetSelect(_selected);
            return;
        }

        foreach (var m in _moves)
        {
            if(m.Unit == _unit)
            {
                m.To.SetSelect(_available);
            }
        }
    }
}
