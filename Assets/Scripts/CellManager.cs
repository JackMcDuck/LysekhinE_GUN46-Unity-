using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static Primitives;

public class CellManager : MonoBehaviour
{
    private Cell[] _cells;
    private Dictionary<CellNeighbor, Cell> _neighbours;

    public event Action<Cell> OnCellClicked;

    public bool TryGet(Cell source, NeighbourType type, out Cell cell)
    {
        var data = new CellNeighbor(type, source);
        return _neighbours.TryGetValue(data, out cell);
    }
    void Start()
    {
        _cells = FindObjectsOfType<Cell>();
        _neighbours = new Dictionary<CellNeighbor, Cell>(_cells.Length * 8); 
        var positions = Array.ConvertAll(_cells, t => t.transform.position);
        var distance = 0f;

        for (int i = 0; i < _cells.Length; i++)
        {
            _cells[i].OnPointerClickEvent += OnCellClicked;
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
}
