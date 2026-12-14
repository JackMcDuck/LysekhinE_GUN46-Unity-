using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{

    [SerializeField] private MeshRenderer _focusMesh;
    [SerializeField] private MeshRenderer _selectMesh;
    [SerializeField] private MeshRenderer _cellMesh;
    public Unit Unit { get; set; }
    public Vector2Int Coord { get; set; }

    public event Action<Cell> OnPointerClickEvent;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left) return;
        OnPointerClickEvent?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _focusMesh.enabled = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _focusMesh.enabled = false;
    }

    public void SetSelect(Material material)
    {
        _selectMesh.sharedMaterial = material;
        _selectMesh.enabled = true;
    }

    public void ResetSelect()
    {
        _selectMesh.enabled = false;     
    }

    public void ResetFocus() => _focusMesh.enabled = false;

    public void SetColor(Material material) =>
        _cellMesh.sharedMaterial = material;

}
