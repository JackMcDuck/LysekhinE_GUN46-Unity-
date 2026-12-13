using System;
using System.Collections.Generic;
using UnityEngine;
using static Primitives;

public class Battlefield : MonoBehaviour
{
    [SerializeField] private Unit _player1Prefab;
    [SerializeField] private Unit _player2Prefab;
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
        //var data = new CellNeighbor(type, source);
        //return _neighbours.TryGetValue(data, out cell);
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

    /*
    void Start()
    {
        _cells = FindObjectsOfType<Cell>();
        _neighbours = new Dictionary<CellNeighbor, Cell>(_cells.Length * 8); 
        var positions = Array.ConvertAll(_cells, t => t.transform.position);
        var distance = 0f;

        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i].OnPointerClickEvent += cell => OnCellClicked?.Invoke(cell);
            for (int j = 0; j < _cells.Length; j++)
            {
                if(i == j) continue;
                var source = positions[i];
                var destination = positions[j];

                var forward = destination.z.CompareTo(source.z);
                var right = destination.x.CompareTo(source.x);
                var type = (forward, right) switch
                {
                    (1, 1) => NeighbourType.ForwardRight,
                    (1, 0) => NeighbourType.Forward,
                    (1,-1) => NeighbourType.ForwardLeft,
                    (0, 1) => NeighbourType.Right,
                    (0,-1) => NeighbourType.Left,
                    (-1,1) => NeighbourType.BackwardRight,
                    (-1,0) => NeighbourType.Backward,
                    (-1,-1) => NeighbourType.BackwardLeft,
                    _ => default
                };
                var key = new CellNeighbor(type, _cells[i]);
                var check = _neighbours.TryGetValue(key, out var cell)
                    ? Vector3.Distance(source, cell.transform.position)
                    : float.MaxValue;

                distance = Vector3.Distance(source, destination);
                if(distance < check)
                {
                    _neighbours[key] = _cells[j];
                }
            }


        }
        var units = FindObjectsOfType<Unit>();
        for (int i = 0, index; i < units.Length; i++)
        {
            (distance, index) = (float.MaxValue, -1);
            var position = units[i].transform.position;
            for (int j = 0; j < positions.Length; j++)
            {
                var calc = Vector3.Distance(position, positions[j]);
                if(calc < distance)
                {
                    (distance, index) = (calc, j);
                }
            }

            units[i].Cell = _cells[index];
            _cells[index].Unit = units[i];
        }
    }

    private readonly struct CellNeighbor : IEquatable<CellNeighbor>
    {
        private readonly NeighbourType _type;
        private readonly Cell _value;

        public CellNeighbor(NeighbourType type, Cell value)
        {
            _type = type;
            _value = value;
        }
        public bool Equals(CellNeighbor other)
        {
            return _type == other._type && Equals(_value, other._value);

        }

        public override bool Equals(object obj)
        {
            return obj is CellNeighbor other && Equals(other);
        }

        public override int GetHashCode()
        {
            return unchecked(HashCode.Combine(_type, _value) - 13);
        }
    }
    */
}
