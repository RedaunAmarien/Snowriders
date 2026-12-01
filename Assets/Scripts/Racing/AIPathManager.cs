//using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Splines;

public class AIPathManager : MonoBehaviour
{
    public enum NavigationType { Waypoints, Spline, NavMesh };
    public NavigationType navigationType = NavigationType.Waypoints;
    [SerializeField] SplineContainer container;
    public AIWaypoint[] waypoints;
    public int startWaypoint;

    private void OnValidate()
    {
        if (waypoints.Length > 0 || container == null)
            return;

        if (container.Spline != null && navigationType == NavigationType.Waypoints)
        {
            waypoints = new AIWaypoint[container.Spline.Count()];
            for (int i = 0; i < container.Spline.Count(); i++)
            {
                BezierKnot current = container.Spline[i];
                waypoints[i].Position = new(current.Position.x, current.Position.y, current.Position.z);
                waypoints[i].Radius = 5;
                waypoints[i].NextUp = new int[1] {(i + 1) % container.Spline.Count()}; 
            }
        }
    }
}
