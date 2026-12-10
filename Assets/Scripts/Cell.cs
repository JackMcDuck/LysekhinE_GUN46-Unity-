using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{

    [SerializeField] private MeshRenderer _focusMesh;
    [SerializeField] private MeshRenderer _selectMesh;
    public Unit Unit;


    public event Action<Cell> OnPointerClickEvent;

    public void OnPointerClick(PointerEventData eventData)
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _focusMesh.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _focusMesh.enabled = false;
    }

    private void SetSelect(Material material)
    {
        _selectMesh.material = material;
        _selectMesh.enabled = true;
    }

    private void ResetSelect()
    {
        _selectMesh.enabled = false;        
    }

}
