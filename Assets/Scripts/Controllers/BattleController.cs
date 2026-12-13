using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static Primitives;

public class BattleController : MonoBehaviour
{
    [SerializeField] private Battlefield _field;
    [SerializeField] private PlayerController _player;
    [SerializeField] private InputActionReference _confirm;
    [SerializeField] private InputActionReference _cancel;
    [SerializeField] private Material _selected;
    [SerializeField] private Material _available;
    [SerializeField] private TurnPanel _turnPanel;

    private CheckersCommand _command;
    private MoveFinder _finder;
    private Team _team = Team.Player1;

    private void Start()
    {
        _finder = new MoveFinder(_field);
        _command = new CheckersCommand(_field, _selected, _available);

        _field.OnCellClicked += OnCellClicked;
        _confirm.action.performed += OnConfirm;
        _cancel.action.performed += OnCancel;
        _confirm.action.Enable();
        _cancel.action.Enable();

        StartTurn();
    }


    private void OnCellClicked(Cell cell)
    {
        if(!_player.IsBusy)
        {
            _command.Interact(cell);
        }
    }

    private void OnConfirm(InputAction.CallbackContext context)
    {
        if(_player.IsBusy || !_command.TryConfirm(out var move))
        {
            return;
        }

        _command.Begin(new List<Move>());
        _player.Execute(move, () => FinishMove(move));
    }


    private void OnCancel(InputAction.CallbackContext context)
    {
        if (!_player.IsBusy)
        {
            _command.Cancel();
        }
    }

    private void StartTurn()
    {
        _turnPanel.Show(_team);
        var units = _field.Cells
            .Where(c => c.Unit != null && c.Unit.Team == _team)
            .Select(c => c.Unit);
        _command.Begin(_finder.GetTurnMoves(units));
    }

    private void FinishMove(Move move)
    {
        if(move.Captured != null)
        {
            var next = _finder.GetMoves(move.Unit)
                .Where(m => m.Captured != null)
                .ToList();
            if(next.Count > 0)
            {
                _command.Begin(next);
                return;
            }
        }
        _team = _team == Team.Player1 ? Team.Player2 : Team.Player1;
        StartTurn();
    }


    private void OnDestroy()
    {
        _field.OnCellClicked -= OnCellClicked;
        _confirm.action.performed -= OnConfirm;
        _cancel.action.performed -= OnCancel;
    }

}
