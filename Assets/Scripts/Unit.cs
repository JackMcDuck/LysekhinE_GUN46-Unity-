using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Unit : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    private Cell _currentCell;

    public Cell Cell;
    public event Action OnMoveEndCallback;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(_currentCell != null)
        {
            _currentCell.OnPointerClick(eventData);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if(_currentCell != null)
        {
            _currentCell.OnPointerEnter(eventData);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if(_currentCell != null)
        {
            _currentCell.OnPointerExit(eventData);
        }
    }

    public void Move(Cell cell)
    {
        _currentCell = cell;
        transform.position = cell.transform.position;
        OnMoveEndCallback.Invoke();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
