using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Checkpoint
{
    public Vector3 position;
    public float rotation;
    public float size = 20;
    public int checkValue = -1;
    public int[] nextUp = new int[1];

    [Tooltip("The location to respawn at, relative to the object's transform.")]
    public Vector3 respawnPositionOffset = new(0, -5, 5);
    [Tooltip("The rotation to respawn at, in world rotation.")]
    public float respawnRotation;
    public enum CheckpointType { Normal, Start, Finish, Lift };
    public CheckpointType type;

    public Checkpoint(Vector3 pos)
    {
        position = pos;
    }

    public Vector3 Forward
    {
        get
        {
            return Quaternion.Euler(0, rotation, 0) * Vector3.forward;
        }
    }

    public Vector3 LocalCorner(int index)
    {
        float radiu = size / 2f;
        Vector3 cornerPosition = position;
        switch (index)
        {
            case 0:
                cornerPosition = new Vector3(-radiu, -radiu, 0);
                break;
            case 1:
                cornerPosition = new Vector3(-radiu, radiu, 0);
                break;
            case 2:
                cornerPosition = new Vector3(radiu, radiu, 0);
                break;
            case 3:
                cornerPosition = new Vector3(radiu, -radiu, 0);
                break;
            default:
                Debug.Log("Corner " + index + " not defined.");
                break;
        }
        return cornerPosition;
    }

    public Vector3 WorldCorner(int index)
    {
        return Quaternion.Euler(0, rotation, 0) * LocalCorner(index) + position;
    }
}
