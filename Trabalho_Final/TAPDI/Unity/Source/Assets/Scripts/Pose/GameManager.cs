using UnityEngine;
using TMPro;
using System.Collections;

public class GameManager : MonoBehaviour
{
    [System.Serializable]
    public struct Limb
    {
        public Transform jointPoint;  
        public Renderer linkVisual;   
        public int parentIndex;       
    }

    [Header("Timings")]
    public float calibrationTime = 10.0f;
    public float playTime = 10.0f;
    public float restTime = 5.0f;

    [Header("Player Configuration")]
    public Transform neck;          
    public Limb[] playerLimbs;      
    public bool debugProbes = false; 
    public GameObject studioRoot;   
    [HideInInspector] public float[] calibratedLimbLengths; 

    [Header("Visualization")]
    public WallGenerator wallGenerator;
    public float wallStartDistance = 10.0f; 
    public float wallEndDistance = -2.0f;   
    public PosePreview posePreview; 

    [Header("Data")]
    public PoseData[] allPoses;

    [Header("UI")]
    public TMP_Text timerText;
    public TMP_Text scoreText;
    public TMP_Text statusText;

    private float currentScore = 0f;
    private PoseData currentTargetPose;
    private int lastPoseIndex = -1; 
    private Color[] originalColors;

    [ContextMenu("Calibrate Body Size")]
    public void CalibrateBody()
    {
        if (neck == null || playerLimbs == null || playerLimbs.Length == 0)
        {
            Debug.LogError("Configure Neck and Limbs before calibrating!");
            return;
        }

        calibratedLimbLengths = new float[playerLimbs.Length];
        for (int i = 0; i < playerLimbs.Length; i++)
        {
            Limb limb = playerLimbs[i];
            if (limb.jointPoint != null)
            {
                Transform parentTrans = neck;
                if (limb.parentIndex >= 0 && limb.parentIndex < playerLimbs.Length)
                {
                    parentTrans = playerLimbs[limb.parentIndex].jointPoint;
                }

                if (parentTrans != null)
                {
                    calibratedLimbLengths[i] = Vector3.Distance(limb.jointPoint.position, parentTrans.position);
                }
            }
        }
        Debug.Log($"Calibration Complete! {calibratedLimbLengths.Length} limbs measured.");
        
        AlignStudioWithFeet();
    }

    void AlignStudioWithFeet()
    {
        if (studioRoot == null || neck == null) return;

        float feetY = GetAnchorPoint().y;
        Vector3 currentPos = studioRoot.transform.position;
        studioRoot.transform.position = new Vector3(currentPos.x, feetY, currentPos.z);
    }

    void InitializePlayerPhysics()
    {
        foreach (Limb limb in playerLimbs)
        {
            if (limb.jointPoint != null)
            {
                LimbProbes probes = limb.jointPoint.GetComponent<LimbProbes>();
                if (probes == null)
                {
                    probes = limb.jointPoint.gameObject.AddComponent<LimbProbes>();
                }

                probes.endTransform = limb.jointPoint;
                
                if (limb.parentIndex >= 0 && limb.parentIndex < playerLimbs.Length)
                {
                    probes.startTransform = playerLimbs[limb.parentIndex].jointPoint;
                }
                else
                {
                    probes.startTransform = neck;
                }

                probes.debugVisually = debugProbes; 
                probes.Initialize();
            }
        }
    }

    Vector3 GetAnchorPoint()
    {
        if (playerLimbs == null || playerLimbs.Length == 0 || neck == null) return Vector3.zero;
        
        float minY = neck.position.y;
        
        foreach (var limb in playerLimbs)
        {
            if (limb.jointPoint != null)
            {
                if (limb.jointPoint.position.y < minY)
                {
                    minY = limb.jointPoint.position.y;
                }
            }
        }
        
        return new Vector3(neck.position.x, minY, neck.position.z);
    }

    IEnumerator Start()
    {
        allPoses = Resources.LoadAll<PoseData>("Poses");
        Debug.Log($"[GameManager] Loaded {allPoses.Length} poses.");

        InitializePlayerPhysics();

        originalColors = new Color[playerLimbs.Length];
        for (int i = 0; i < playerLimbs.Length; i++)
        {
            if (playerLimbs[i].linkVisual != null)
            {
                originalColors[i] = playerLimbs[i].linkVisual.material.color;
            }
        }

        if (statusText)
        {
            statusText.text = "T-POSE FOR CALIBRATION";
            statusText.color = Color.yellow;
        }
        
        yield return new WaitForSeconds(calibrationTime);

        CalibrateBody();

        if (statusText)
        {
            statusText.text = "CALIBRATED!";
            statusText.color = Color.green;
        }
        
        yield return new WaitForSeconds(1.0f); 

        StartCoroutine(GameLoop());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            OpenPoseLauncher launcher = FindObjectOfType<OpenPoseLauncher>();
            if (launcher != null)
            {
                launcher.enabled = false; 
            }

            UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
        }
    }

    IEnumerator GameLoop()
    {
        while (true)
        {
            PickRandomPose();

            if (wallGenerator != null && currentTargetPose != null)
            {
                Vector3 anchor = GetAnchorPoint();
                wallGenerator.SpawnWall(currentTargetPose, anchor, playerLimbs, calibratedLimbLengths, false);
                wallGenerator.SetWallPosition(0f, wallStartDistance, wallEndDistance);
            }

            if (statusText)
            {
                statusText.text = "FIT THE WALL!";
                statusText.color = Color.yellow;
            }

            float timer = playTime;
            while (timer > 0)
            {
                timer -= Time.deltaTime;
                float progress = 1f - (timer / playTime);
                float currentZ = wallStartDistance; 

                if (wallGenerator != null)
                {
                    currentZ = Mathf.Lerp(wallStartDistance, wallEndDistance, progress);
                    wallGenerator.SetWallPosition(progress, wallStartDistance, wallEndDistance);
                }

                if (currentZ >= -0.1f) 
                {
                    CalculateScoreAndColor();
                }

                UpdateUI(timer);
                yield return null;
            }

            if (statusText)
            {
                statusText.text = currentScore > 95f ? "PASSED!" : "HIT THE WALL!";
                statusText.color = currentScore > 95f ? Color.green : Color.red;
            }

            if (wallGenerator) wallGenerator.ClearWall();
            ResetPlayerColors();
            ResetAllProbes(); 

            timer = restTime;
            while (timer > 0)
            {
                timer -= Time.deltaTime;
                UpdateUI(timer);
                yield return null;
            }
        }
    }

    void PickRandomPose()
    {
        if (allPoses.Length > 0)
        {
            int newIndex = Random.Range(0, allPoses.Length);
            
            if (allPoses.Length > 1)
            {
                int attempts = 0;
                while (newIndex == lastPoseIndex && attempts < 10)
                {
                    newIndex = Random.Range(0, allPoses.Length);
                    attempts++;
                }
            }

            lastPoseIndex = newIndex;
            currentTargetPose = allPoses[newIndex];
        }
            
        if (posePreview != null && currentTargetPose != null)
        {
            Vector3 anchor = GetAnchorPoint();
            posePreview.ShowPose(currentTargetPose, anchor, playerLimbs, calibratedLimbLengths);
        }
    }

    void CalculateScoreAndColor()
    {
        if (playerLimbs == null) return;

        float totalScoreSum = 0f;
        int activeLimbs = 0;

        foreach (Limb limb in playerLimbs)
        {
            if (limb.jointPoint == null) continue;
            
            LimbProbes probes = limb.jointPoint.GetComponent<LimbProbes>();
            if (probes != null)
            {
                activeLimbs++;
                float limbScore = probes.GetSafePercentage(); 
                totalScoreSum += limbScore;

                if (limb.linkVisual != null)
                {
                    limb.linkVisual.material.color = Color.Lerp(Color.red, Color.green, limbScore);
                }
            }
        }

        if (activeLimbs > 0)
        {
            currentScore = (totalScoreSum / activeLimbs) * 100f;
        }
        else
        {
            currentScore = 0f;
        }
    }

    void ResetPlayerColors()
    {
        for (int i = 0; i < playerLimbs.Length; i++)
        {
            if (playerLimbs[i].linkVisual != null)
            {
                playerLimbs[i].linkVisual.material.color = originalColors[i];
            }
        }
    }

    void UpdateUI(float time)
    {
        if (timerText) timerText.text = time.ToString("F1") + "s";
        if (scoreText) scoreText.text = currentScore.ToString("F0") + "%";
    }

    void ResetAllProbes()
    {
        if (playerLimbs == null) return;
        foreach (Limb limb in playerLimbs)
        {
            if (limb.jointPoint != null)
            {
                LimbProbes probes = limb.jointPoint.GetComponent<LimbProbes>();
                if (probes != null)
                {
                    probes.ResetProbes();
                }
            }
        }
    }
}