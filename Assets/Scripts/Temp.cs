using UnityEngine;

public class MoveTest : MonoBehaviour
{
    [SerializeField] private Battlefield _field;
    [SerializeField] private Material _available;

    private void Start()
    {
        var finder = new MoveFinder(_field);

        _field.OnCellClicked += cell =>
        {
            foreach (var c in _field.Cells) c.ResetSelect();
            if (cell.Unit == null) return;
            foreach (var move in finder.GetMoves(cell.Unit))
                move.To.SetSelect(_available);
        };
    }
}
