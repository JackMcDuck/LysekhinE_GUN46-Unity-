using System;
using UnityEngine;
using UnityEngine.EventSystems;
using static Primitives;

public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    //private Cell _currentCell;

    [SerializeField] private Team _team;
    [SerializeField] private GameObject _crown;

    public Team Team => _team;
    public UnitType Type {get; private set; } = UnitType.Man;
    public Cell Cell;
    public event Action OnMoveEndCallback;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(Cell != null)
        {
            Cell.OnPointerClick(eventData);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(Cell != null)
        {
            Cell.OnPointerEnter(eventData);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(Cell != null)
        {
            Cell.OnPointerExit(eventData);
        }
    }

    public void Move(Cell cell)
    {
        Cell = cell;
        transform.position = cell.transform.position;
        OnMoveEndCallback.Invoke();
    }

    public void Promote()
    {
        Type = UnitType.King;
        _crown.SetActive(true);
    }

}
