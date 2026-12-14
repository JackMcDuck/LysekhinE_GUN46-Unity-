using System;
using System.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _animationDuration = 0.3f;

    public bool IsBusy {get; private set; }
    
    public void Execute(Move move, Action onDone)
    {
        StartCoroutine(Moving(move, onDone));
    }

    private IEnumerator Moving(Move move, Action onDone)
    {
        IsBusy = true;

        var unit = move.Unit;
        var start = unit.transform.position;
        var end = move.To.transform.position + (start - unit.Cell.transform.position);

        for(float t = 0; t < _animationDuration; t += Time.deltaTime)
        {
            unit.transform.position = Vector3.Lerp(start, end, t / _animationDuration);
            yield return null;
        }
        unit.transform.position = end;

        unit.Cell.Unit = null;
        unit.Cell = move.To;
        move.To.Unit = unit;

        if(move.Captured != null)
        {
            move.Captured.Cell.Unit = null;
            Destroy(move.Captured.gameObject);
        }

        var lastRow = unit.Team == Primitives.Team.Player1 ? 7 : 0;
        if(move.To.Coord.y == lastRow)
        {
            unit.Promote();
        }

        IsBusy = false;
        onDone();
    }
}
