using System;
using System.Collections.Generic;
using UnityEngine;
using static Primitives;

public class Battlefield : MonoBehaviour
{
    [SerializeField] private Unit _player1Prefab;
    [SerializeField] private Unit _player2Prefab;
    [SerializeField] private CellPaletteSettings _palette;
    public CellPaletteSettings Palette => _palette;
    private float _unitHeight = 0.4f;
    private float _cellSize = 1f;
    public IEnumerable<Cell> Cells => _cells.Values;
    private readonly Dictionary<Vector2Int, Cell> _cells = new();
    private Vector3 _origin;

    public event Action<Cell> OnCellClicked;


    private void Awake()
    {
        var cells = FindObjectsOfType<Cell>();
        _origin = cells[0].transform.position;
        foreach(var cell in cells)
        {
            _origin = Vector3.Min(_origin, cell.transform.position);
        }

        foreach(var cell in cells)
        {
            cell.Coord = ToCoord(cell.transform.position);
            _cells.Add(cell.Coord, cell);
            cell.OnPointerClickEvent += c => OnCellClicked?.Invoke(c);
            var isDark = (cell.Coord.x + cell.Coord.y) % 2 != 0;
            cell.SetColor(isDark ? _palette.DarkCell : _palette.LightCell);
        }

        SpawnUnits();
    }

    private void SpawnUnits()
    {
        foreach (var cell in _cells.Values)
        {
            var c = cell.Coord;
            if((c.x + c.y) % 2 == 0) continue;
            if(c.y is 3 or 4) continue;

            var prefab = c.y < 3 ? _player1Prefab : _player2Prefab;
            var position = cell.transform.position + Vector3.up * _unitHeight;
            var unit = Instantiate(prefab, position, Quaternion.identity, transform);

            unit.GetComponentInChildren<MeshRenderer>().sharedMaterial = unit.Team == Team.Player1
                ? _palette.Player1
                : _palette.Player2;
            unit.Cell = cell;
            cell.Unit = unit;
        }
    }

    private Vector2Int ToCoord(Vector3 position)
    {
        return new(
            Mathf.RoundToInt((position.x - _origin.x) / _cellSize),
            Mathf.RoundToInt((position.z - _origin.z) / _cellSize));
    }

    public bool TryGet(Cell source, NeighbourType type, out Cell cell)
    {
        return _cells.TryGetValue(source.Coord + Offset(type), out cell);
    }

    private static Vector2Int Offset(NeighbourType type) => type switch
    {
        NeighbourType.Forward => new(0, 1),
        NeighbourType.ForwardRight => new(1, 1),
        NeighbourType.Right => new(1, 0),
        NeighbourType.BackwardRight => new(1, -1),
        NeighbourType.Backward => new(0, -1),
        NeighbourType.BackwardLeft => new(-1, -1),
        NeighbourType.Left => new (-1, 0),
        NeighbourType.ForwardLeft => new(-1, 1),
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

}
