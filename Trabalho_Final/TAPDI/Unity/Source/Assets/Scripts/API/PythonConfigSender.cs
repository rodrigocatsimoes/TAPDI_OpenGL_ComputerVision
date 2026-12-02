using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Text;

[System.Serializable]
public class PythonConfigData
{
    public float pose_threshold;
    public int pose_inWidth;
    public int pose_inHeight;
    public bool show_forward_time; 
    public int tm_top_margin;
    public float tm_scale;
    public float viola_interval;
    public float vj_scaleFactor;
    public int vj_minNeighbors;
    public int camera_index;
}

public class PythonConfigSender : MonoBehaviour
{
    public string serverUrl = "http://127.0.0.1:5000/vars";
    public int currentCameraIndex = 0; 

    void Start()
    {
        StartCoroutine(SyncLoop());
    }

    IEnumerator SyncLoop()
    {
        while (true)
        {
            PythonConfigData config = new PythonConfigData();
            config.pose_threshold = GameSettings.GetPoseThreshold();
            config.pose_inWidth = GameSettings.GetPoseWidth();
            config.pose_inHeight = GameSettings.GetPoseHeight();
            config.show_forward_time = GameSettings.GetShowTime();
            config.tm_top_margin = GameSettings.GetTmMargin();
            config.tm_scale = GameSettings.GetTmScale();
            config.viola_interval = GameSettings.GetViolaInterval();
            config.vj_scaleFactor = GameSettings.GetVjScale();
            config.vj_minNeighbors = GameSettings.GetVjNeighbors();
            config.camera_index = currentCameraIndex;

            string json = JsonUtility.ToJson(config);
            
            using (UnityWebRequest request = new UnityWebRequest(serverUrl, "POST"))
            {
                byte[] bodyRaw = Encoding.UTF8.GetBytes(json);
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                yield return request.SendWebRequest();
            }

            yield return new WaitForSeconds(2.0f);
        }
    }
}