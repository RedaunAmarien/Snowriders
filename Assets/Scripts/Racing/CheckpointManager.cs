using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class CheckpointManager : MonoBehaviour
{
    [SerializeField] GameObject meshHoldPrefab;
    [SerializeField] List<GameObject> meshHolders;
    public List<Checkpoint> checkpoints = new();
    public List<Mesh> triggerZones = new();

    private void OnValidate()
    {
        UpdateTriggers();
    }

    public void UpdateTriggers()
    {
        triggerZones.Clear();
        meshHolders.Clear();
        if (meshHoldPrefab)
        {
            for (int i = 0; i < checkpoints.Count; i++)
            {
                for (int j = 0; j < checkpoints[i].nextUp.Length; j++)
                {
                    string currentName = string.Format("{0}, {1}", i.ToString(), j.ToString());
                    if (transform.Find(currentName))
                    {
                        meshHolders.Insert(i, transform.Find(currentName).gameObject);
                    }
                    else
                    {
                        GameObject obj = GameObject.Instantiate(meshHoldPrefab, /*checkpoints[i].position, Quaternion.Euler(0, checkpoints[i].rotationY, 0),*/ transform);
                        obj.name = currentName;
                        meshHolders.Add(obj);
                    }
                }
            }
        }

        //Mesh fullMesh = new();
        //fullMesh.vertices = new Vector3[8 * checkpoints.Count];
        //List<int> allIndices = new();
        for (int i = 0; i < checkpoints.Count; i++)
        {
            for (int j = 0; j < checkpoints[i].nextUp.Length; j++)
            {
                if (checkpoints[i].nextUp[j] == 0)
                    break;

                Mesh newMesh = new();
                newMesh.vertices = new Vector3[8];
                List<Vector3> verts = new()
                {
                    checkpoints[i].WorldCorner(0),
                    checkpoints[i].WorldCorner(1),
                    checkpoints[i].WorldCorner(2),
                    checkpoints[i].WorldCorner(3),
                    checkpoints[checkpoints[i].nextUp[j]].WorldCorner(0),
                    checkpoints[checkpoints[i].nextUp[j]].WorldCorner(1),
                    checkpoints[checkpoints[i].nextUp[j]].WorldCorner(2),
                    checkpoints[checkpoints[i].nextUp[j]].WorldCorner(3),

                    //checkpoints[i + 1].CornerA,
                    //new(checkpoints[i+1].CornerA.x, checkpoints[i+1].CornerB.y, checkpoints[i+1].CornerA.z),
                    //checkpoints[i + 1].CornerB,
                    //new(checkpoints[i+1].CornerB.x, checkpoints[i+1].CornerA.y, checkpoints[i+1].CornerB.z),
                };
                List<int> indices = new()
            {
                // Clockwise
                0,1,2,3,
                7,6,5,4,
                4,5,1,0,
                3,2,6,7,
                2,1,5,6,
                0,3,7,4,

                // Counter-Clockwise
                //3,2,1,0,
                //4,5,6,7,
                //0,1,5,4,
                //7,6,2,3,
                //6,5,1,2,
                //4,7,3,0
            };
                newMesh.SetVertices(verts);
                newMesh.SetIndices(indices, MeshTopology.Quads, 0);
                newMesh.RecalculateBounds();
                newMesh.MarkModified();
                newMesh.UploadMeshData(true);
                newMesh.name = string.Format("Trigger Mesh {0} > {1}", i, checkpoints[i].nextUp[j]);

                triggerZones.Add(newMesh);

                //for (int j = 0; j < 8; j++)
                //{
                //    //int newindex = (i * 8) + j;
                //    fullMesh.vertices[i * 8 + j] = (verts[j]);

                //    int[] tri = { i * 8 + j, i * 8 + ((j + 1) % 8), i * 8 + ((j + 2) % 8) };
                //    allIndices.AddRange(tri);
                //}

                MeshCollider coll = meshHolders[i].GetComponent<MeshCollider>();
                //obj.transform.SetPositionAndRotation(checkpoints[i].position, Quaternion.Euler(0, checkpoints[i].rotationY, 0));
                coll.sharedMesh = newMesh;
                coll.convex = true;
                coll.isTrigger = true;
                //meshHolders[i].GetComponent<MeshFilter>().mesh = newMesh;

            }
        }
        //fullMesh.SetIndices(allIndices.ToArray(), MeshTopology.Triangles, 0);
        //fullMesh.name = "NewMesh";
        //fullMesh.MarkModified();
        //fullMesh.UploadMeshData(true);
    }

    public Checkpoint GetCheckpoint(string name)
    {
        return checkpoints[int.Parse(name.Split(',')[0])];
    }
}

public static class MeshExtension
{
    public static bool IsPointInside(this Mesh aMesh, Vector3 aLocalPoint)
    {
        var verts = aMesh.vertices;
        var tris = aMesh.triangles;
        int triangleCount = tris.Length / 3;
        for (int i = 0; i < triangleCount; i++)
        {
            var V1 = verts[tris[i * 3]];
            var V2 = verts[tris[i * 3 + 1]];
            var V3 = verts[tris[i * 3 + 2]];
            var P = new Plane(V1, V2, V3);
            if (P.GetSide(aLocalPoint))
                return false;
        }
        return true;
    }
}