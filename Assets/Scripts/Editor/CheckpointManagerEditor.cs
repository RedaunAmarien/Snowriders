using UnityEngine;
using UnityEditor;
using UnityEngine.ProBuilder.MeshOperations;

[CustomEditor(typeof(CheckpointManager))]
public class CheckpointManagerEditor : Editor
{
    CheckpointManager manager;

    void OnEnable()
    {
        manager = target as CheckpointManager;
    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Clear All Check Values"))
            manager.ClearValues();
        if (GUILayout.Button("Default All Check Values"))
            manager.DefaultValues();
    }

    private void OnSceneGUI()
    {
        //Event guiEvent = Event.current;

        //Ray mouseRay = HandleUtility.GUIPointToWorldRay(guiEvent.mousePosition);
        //float height = 0;
        //float dist = (height - mouseRay.origin.y) / mouseRay.direction.y;
        //Vector3 mousePosition = mouseRay.GetPoint(dist);

        //if (guiEvent.type == EventType.MouseDown && guiEvent.button == 0)
        //{
        //    Undo.RecordObject(manager, "Add Checkpoint");
        //    manager.checkpoints.Add(new(mousePosition));
        //    //manager.checkpoints[^0].nextUp[0] = manager.checkpoints.Count;
        //}

        //if (guiEvent.type == EventType.Layout)
        //{
        //    HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
        //}

        Draw();
    }

    void Draw()
    {
        for (int i = 0; i < manager.checkpoints.Count; i++)
        {
            Checkpoint current = manager.checkpoints[i];

            Handles.color = Color.cyan;
            Vector3 respawnPos = Handles.FreeMoveHandle(current.position + current.respawnPositionOffset, 1, Vector3.zero, Handles.CylinderHandleCap);
            if (current.respawnPositionOffset != respawnPos - current.position)
            {
                Undo.RecordObject(manager, "Move Checkpoint");
                current.respawnPositionOffset = respawnPos - current.position;
                manager.UpdateTriggers();
            }

            Handles.color = Color.pink;
            Quaternion respawnRot = Handles.FreeRotateHandle(Quaternion.Euler(0, current.respawnRotation, 0), current.position + current.respawnPositionOffset, 2);
            if (current.respawnRotation != respawnRot.eulerAngles.y)
            {
                Undo.RecordObject(manager, "Move Checkpoint");
                current.respawnRotation = respawnRot.eulerAngles.y;
                manager.UpdateTriggers();
            }

            Handles.color = Color.blue;
            Vector3 newPos = Handles.FreeMoveHandle(current.position, 1, Vector3.zero, Handles.SphereHandleCap);
            if (current.position != newPos)
            {
                Undo.RecordObject(manager, "Move Checkpoint");
                current.position = newPos;
                manager.UpdateTriggers();
            }

            Quaternion rotation = Handles.FreeRotateHandle(Quaternion.Euler(0, current.rotation, 0), current.position, 2);
            if (current.rotation != rotation.eulerAngles.y)
            {
                Undo.RecordObject(manager, "Rotate Checkpoint");
                current.rotation = rotation.eulerAngles.y;
                manager.UpdateTriggers();
            }

            Handles.color = Color.yellow;
            float size = Handles.RadiusHandle(Quaternion.identity, current.position, current.size / 2f);
            if (current.size != size * 2f)
            {
                Undo.RecordObject(manager, "Resize Checkpoint");
                current.size = size * 2f;
                manager.UpdateTriggers();
            }

            Handles.color = Color.yellow;
            Handles.DrawLine(current.position, current.position + current.Forward * 3, 2);
            Handles.DrawLine(current.respawnPositionOffset + current.position, current.position + current.respawnPositionOffset + Quaternion.Euler(0, current.respawnRotation, 0) * Vector3.forward * 3);

            GUIStyle style = new();
            if (current.checkValue == -1)
                style.normal.textColor = Color.black;
            else
                style.normal.textColor = Color.red;
            Handles.Label(current.position, "Check " + i + ": " + current.checkValue, style);
            //Handles.FreeMoveHandle((current.cornerA + current.cornerB) / 2f, .25f, Vector3.zero, Handles.CircleHandleCap);
            //Handles.DrawLine(manager.triggerZones[i].bounds.min, manager.triggerZones[i].bounds.max);
        }
    }
}