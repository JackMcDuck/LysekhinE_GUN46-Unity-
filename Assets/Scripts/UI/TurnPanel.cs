using TMPro;
using UnityEngine;
using static Primitives;

public class TurnPanel : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _label;

    public void Show(Team team)
    {
        _label.text = team == Team.Player1 ? "First player's turn" : "Second player's turn";
    }
}
