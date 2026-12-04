using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct AIWaypoint
{
    [field:SerializeField]
    public Vector3 Position { get; set; }

    [field:SerializeField]
    public float Radius { get; set; }

    [field:SerializeField]
    public int[] NextUp { get; set; }
    public float[] nextUpChances;

    public bool beforeJump;
}
