using UnityEngine;
using System.Collections.Generic;
using static GameManager;

public class WallGenerator : MonoBehaviour
{
    [Header("Hole Configuration")]
    public GameObject holeShapePrefab;
    public Material holeMaterial; 

    [Header("Wall Configuration")]
    public Material wallMaterial; 
    public Vector2 wallSize = new Vector2(10f, 10f); 

    [Header("Debug")]
    public bool debugSafeZones = false; 
    public Material debugSafeZoneMaterial; 

    [Tooltip("Extra thickness of the hole")]
    public float thicknessMultiplier = 1.2f; 

    [Tooltip("Shrinks physical collider relative to visual for precision")]
    public float colliderShrink = 0.08f; 

    [Tooltip("Percentage of limb covered by hole")]
    [Range(0.1f, 1.0f)]
    public float coveragePercentage = 1.0f;

    [Tooltip("Extra multiplier ONLY for head")]
    public float headExtensionMultiplier = 1.5f; 

    [Tooltip("Extra length to ensure joint overlap")]
    public float extraLength = 0.15f; 

    private GameObject visualContainer;
    private GameObject colliderContainer;

    public void SpawnWall(PoseData pose, Vector3 centerPos, Limb[] limbs, float[] limbLengths = null, bool isPreview = false, int layer = 0)
    {
        ClearWall();

        // Containers
        visualContainer = new GameObject("VisualContainer");
        visualContainer.transform.parent = this.transform;
        visualContainer.transform.localPosition = Vector3.zero;
        visualContainer.transform.localRotation = Quaternion.identity;
        SetLayerRecursively(visualContainer, layer);

        if (!isPreview)
        {
            colliderContainer = new GameObject("ColliderContainer");
            colliderContainer.transform.parent = this.transform;
            colliderContainer.transform.localPosition = Vector3.zero;
            colliderContainer.transform.localRotation = Quaternion.identity;
        }

        // Hole Mask
        GameObject holeObject = new GameObject("HoleMask");
        holeObject.transform.parent = visualContainer.transform;
        holeObject.transform.localPosition = Vector3.zero;
        holeObject.transform.localRotation = Quaternion.identity;
        holeObject.layer = layer;

        MeshFilter holeFilter = holeObject.AddComponent<MeshFilter>();
        MeshRenderer holeRenderer = holeObject.AddComponent<MeshRenderer>();

        List<CombineInstance> combineInstances = new List<CombineInstance>();
        Vector3[] boneEndPositions = new Vector3[limbs.Length];

        Vector3 hierarchyRoot = centerPos;
        if (pose.rootHeight > 0) hierarchyRoot += Vector3.up * pose.rootHeight;

        for (int i = 0; i < pose.relativeDirections.Length; i++)
        {
            if (i >= limbs.Length) break;

            Vector3 targetDir = pose.relativeDirections[i];
            Limb currentLimb = limbs[i];

            if (targetDir == Vector3.zero || targetDir.sqrMagnitude < 0.001f)
            {
                Vector3 fallbackStart = hierarchyRoot;
                if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < i)
                    fallbackStart = boneEndPositions[currentLimb.parentIndex];
                
                boneEndPositions[i] = fallbackStart;
                continue;
            }

            Vector3 startPos = hierarchyRoot;
            if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < limbs.Length)
            {
                if (currentLimb.parentIndex < i)
                     startPos = boneEndPositions[currentLimb.parentIndex];
                else
                    startPos = boneEndPositions[currentLimb.parentIndex]; 
            }

            float limbLen = 0.5f; 
            if (limbLengths != null && i < limbLengths.Length && limbLengths[i] > 0)
            {
                limbLen = limbLengths[i];
                if (pose.lengthRatios != null && i < pose.lengthRatios.Length && pose.lengthRatios[i] > 0)
                {
                    limbLen *= pose.lengthRatios[i];
                }
            }
            else
            {
                if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < limbs.Length)
                    limbLen = Vector3.Distance(currentLimb.jointPoint.position, limbs[currentLimb.parentIndex].jointPoint.position);
                else
                    limbLen = Vector3.Distance(currentLimb.jointPoint.position, hierarchyRoot);
            }

            if (i == 0) 
            {
                limbLen *= headExtensionMultiplier;
            }

            Vector3 endPos = startPos + (targetDir * limbLen);
            boneEndPositions[i] = endPos;

            float holeLength = (limbLen * coveragePercentage) + extraLength;
            Vector3 centerPosTube = (startPos + endPos) / 2f;

            // Visual Part
            GameObject holePart = Instantiate(holeShapePrefab, visualContainer.transform);
            holePart.transform.position = centerPosTube;
            holePart.transform.rotation = Quaternion.LookRotation(targetDir);
            holePart.layer = layer;

            float thickness = 0.1f;
            if (currentLimb.linkVisual != null)
            {
                thickness = (currentLimb.linkVisual.transform.lossyScale.x + currentLimb.linkVisual.transform.lossyScale.y) / 2f;
            }

            holePart.transform.localScale = new Vector3(
                thickness * thicknessMultiplier,
                thickness * thicknessMultiplier,
                holeLength
            );

            MeshFilter mf = holePart.GetComponent<MeshFilter>();
            if (mf != null)
            {
                CombineInstance ci = new CombineInstance();
                ci.mesh = mf.sharedMesh;
                ci.transform = holeObject.transform.worldToLocalMatrix * holePart.transform.localToWorldMatrix;
                combineInstances.Add(ci);
            }
            DestroyImmediate(holePart);

            // Physical Part
            if (!isPreview && colliderContainer != null)
            {
                GameObject colliderPart = Instantiate(holeShapePrefab, colliderContainer.transform);
                colliderPart.name = "SafeZone_" + i;
                colliderPart.transform.position = centerPosTube;
                colliderPart.transform.rotation = Quaternion.LookRotation(targetDir);
                
                float visualThick = thickness * thicknessMultiplier;
                float physicsThick = Mathf.Max(0.01f, visualThick - colliderShrink);

                colliderPart.transform.localScale = new Vector3(
                    physicsThick,
                    physicsThick,
                    holeLength
                );

                MeshRenderer mr = colliderPart.GetComponent<MeshRenderer>();
                if (mr != null)
                {
                    if (debugSafeZones)
                    {
                        mr.enabled = true;
                        if (debugSafeZoneMaterial != null) mr.material = debugSafeZoneMaterial;
                        else mr.material.color = new Color(1, 0, 0, 0.5f); 
                    }
                    else
                    {
                        mr.enabled = false;
                    }
                }

                colliderPart.AddComponent<SafeZone>();
                CapsuleCollider cc = colliderPart.AddComponent<CapsuleCollider>();
                cc.isTrigger = true;
                cc.direction = 2; 
            }
        }

        if (combineInstances.Count > 0)
        {
            Mesh finalMesh = new Mesh();
            finalMesh.name = "CombinedHoleMesh";
            finalMesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            finalMesh.CombineMeshes(combineInstances.ToArray(), true, true);
            
            holeFilter.mesh = finalMesh;
            
            if (holeMaterial != null)
                holeRenderer.material = holeMaterial;
        }

        // Wall Visual
        GameObject wallPlate = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wallPlate.name = "WallPlate";
        wallPlate.transform.parent = visualContainer.transform;
        wallPlate.layer = layer;

        float diffX = centerPos.x - this.transform.position.x;
        float diffY = centerPos.y - this.transform.position.y;
        
        wallPlate.transform.localPosition = new Vector3(diffX, diffY, 0); 
        
        wallPlate.transform.localScale = new Vector3(wallSize.x, wallSize.y, 0.1f); 

        if (wallMaterial != null)
            wallPlate.GetComponent<Renderer>().material = wallMaterial;
            
        DestroyImmediate(wallPlate.GetComponent<Collider>());
    }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        if (null == obj) return;
        obj.layer = newLayer;
        foreach (Transform child in obj.transform)
        {
            if (null == child) continue;
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    public void SetWallPosition(float progress, float startDistance, float endDistance = -2.0f)
    {
        if (visualContainer != null)
        {
            float currentZ = Mathf.Lerp(startDistance, endDistance, progress);
            visualContainer.transform.localPosition = new Vector3(0, 0, currentZ);
        }
    }

    public void ClearWall()
    {
        if (visualContainer != null) Destroy(visualContainer);
        if (colliderContainer != null) Destroy(colliderContainer);
        
        Transform old = transform.Find("WallContainer");
        if (old != null) Destroy(old.gameObject);
    }
}