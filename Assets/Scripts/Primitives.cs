using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Primitives : MonoBehaviour
{
    public enum NeighbourType
    {
        Forward,
        ForwardRight,
        Right,
        BackwardRight,
        Backward,
        BackwardLeft,
        Left,
        ForwardLeft
    }
    public enum Team
    {
        Player1,
        Player2
    }

}
