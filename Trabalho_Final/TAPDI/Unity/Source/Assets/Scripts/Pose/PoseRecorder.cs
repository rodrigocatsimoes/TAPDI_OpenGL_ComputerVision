using UnityEngine;
using System.Collections.Generic;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PoseRecorder : MonoBehaviour
{
    [Header("Required Reference")]
    public GameManager gameManager; 

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse2)) SavePose();   
    }

    void SavePose()
    {
        if (gameManager == null || gameManager.neck == null)
        {
            Debug.LogError("PoseRecorder: GameManager or Neck not assigned!");
            return;
        }

        float[] referenceLengths = gameManager.calibratedLimbLengths;
        if (referenceLengths == null || referenceLengths.Length == 0)
        {
            Debug.LogWarning("Game not calibrated yet! Wait for T-Pose calibration.");
            return;
        }

        PoseData newPose = ScriptableObject.CreateInstance<PoseData>();
        newPose.poseName = "Pose_" + System.DateTime.Now.ToString("HHmmss");

        List<Vector3> directions = new List<Vector3>();
        List<float> ratios = new List<float>();

        for (int i = 0; i < gameManager.playerLimbs.Length; i++)
        {
            GameManager.Limb currentLimb = gameManager.playerLimbs[i];
            
            if (currentLimb.jointPoint != null)
            {
                Vector3 startPos = gameManager.neck.position;
                
                if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < gameManager.playerLimbs.Length)
                {
                    startPos = gameManager.playerLimbs[currentLimb.parentIndex].jointPoint.position;
                }

                directions.Add((currentLimb.jointPoint.position - startPos).normalized);

                float currentLen = Vector3.Distance(currentLimb.jointPoint.position, startPos);
                float r = 1.0f;
                
                if (i < referenceLengths.Length && referenceLengths[i] > 0)
                {
                    r = currentLen / referenceLengths[i];
                }
                ratios.Add(r);
            }
            else
            {
                directions.Add(Vector3.zero);
                ratios.Add(1.0f);
            }
        }
        
        float minY = gameManager.neck.position.y;
        foreach(var limb in gameManager.playerLimbs)
        {
            if (limb.jointPoint != null && limb.jointPoint.position.y < minY)
                minY = limb.jointPoint.position.y;
        }
        newPose.rootHeight = gameManager.neck.position.y - minY;
        
        newPose.relativeDirections = directions.ToArray();
        newPose.lengthRatios = ratios.ToArray();

#if UNITY_EDITOR
        string folderPath = Application.dataPath + "/Resources/Poses";
        if (!System.IO.Directory.Exists(folderPath))
            System.IO.Directory.CreateDirectory(folderPath);

        string path = "Assets/Resources/Poses/" + newPose.poseName + ".asset";
        
        path = AssetDatabase.GenerateUniqueAssetPath(path);
        
        AssetDatabase.CreateAsset(newPose, path);
        AssetDatabase.SaveAssets();
        Debug.Log($"Pose Saved: {path}");
#endif
    }
}
