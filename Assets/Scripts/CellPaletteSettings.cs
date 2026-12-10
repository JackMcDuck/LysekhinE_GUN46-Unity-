using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New CellPaletteSettings", menuName = "Settings/CellPaletteSettings")]
public class CellPaletteSettings : ScriptableObject
{
    [field: SerializeField, Space(20f)]
    [field: Tooltip("Current cell under unit")]    
    public Material SelectCell {get; private set; }
    
    [field: SerializeField]
    [field: Tooltip("Cell avaliable for move")]
    public Material MoveCell {get; private set; }
    
    [field: SerializeField]
    [field: Tooltip("Cell available for attack")]
    public Material AttackCell {get; private set; }
    
    [field: SerializeField]
    [field: Tooltip("Cell avaliable for both")]
    public Material MoveAndAttackCell {get; private set; }
}
