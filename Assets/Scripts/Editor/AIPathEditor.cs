using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(AIPathManager))]
public class AIPathEditor : Editor
{
    AIPathManager manager;
    void OnEnable()
    {
        manager = target as AIPathManager;
    }

    void OnSceneGUI()
    {
        if (manager.navigationType == AIPathManager.NavigationType.Waypoints)
            DrawWaypoints();
    }

    void DrawWaypoints()
    {
        for (int i = 0; i < manager.waypoints.Length; i++)
        {
            Handles.color = Color.orange;
            Vector3 newPos = Handles.FreeMoveHandle(manager.waypoints[i].Position, 1, Vector3.zero, Handles.SphereHandleCap);
            if (manager.waypoints[i].Position != newPos)
            {
                Undo.RecordObject(manager, "Move Waypoint");
                manager.waypoints[i].Position = newPos;
            }
            Handles.Label(manager.waypoints[i].Position, string.Format("Waypoint {0}", i));

            Handles.color = Color.blue;
            float newRad = Handles.RadiusHandle(Quaternion.identity, manager.waypoints[i].Position, manager.waypoints[i].Radius);
            if (manager.waypoints[i].Radius != newRad)
            {
                Undo.RecordObject(manager, "Change Radius");
                manager.waypoints[i].Radius = newRad;
            }

            Handles.color = Color.green;
            for (int j = 0; j < manager.waypoints[i].NextUp.Length; j++)
            {
                if (manager.waypoints[i].NextUp[j] >= 0)
                    Handles.DrawLine(manager.waypoints[i].Position, manager.waypoints[manager.waypoints[i].NextUp[j]].Position);
            }
        }
    }
}
