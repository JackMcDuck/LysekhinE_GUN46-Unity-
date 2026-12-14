using UnityEngine;

[CreateAssetMenu(fileName = "New CellPaletteSettings", menuName = "Settings/CellPaletteSettings")]
public class CellPaletteSettings : ScriptableObject
{
    [field: SerializeField, Space(20f)]
    [field: Tooltip("Cell avaliable for move")]
    public Material MoveCell {get; private set; }


    [field: SerializeField]
    [field: Tooltip("Cell of moving unit")]    
    public Material SelectCell {get; private set; }
    
    
    [field: SerializeField]
    [field: Tooltip("Cell available for attack")]
    public Material CellToAttack {get; private set; }
    
    [field: SerializeField]
    [field: Tooltip("Cell of attacking unit")]
    public Material AttackingCell {get; private set; }

    [field: SerializeField, Space(20f)]
    [field: Tooltip("Player1 Custom Color")]
    public Material Player1 {get; private set; }

    [field: SerializeField]
    [field: Tooltip("Player2 Custom Color")]
    public Material Player2 {get; private set; }

    [field: SerializeField]
    [field: Tooltip("Light Cell Custom Color")]
    public Material LightCell {get; private set; }

    [field: SerializeField]
    [field: Tooltip("Dark Cell Custom Color")]
    public Material DarkCell {get; private set; }
}
