using UnityEngine;

public static class GameSettings
{
    private const string KEY_PYTHON_PATH = "Settings_PythonPath";
    private const string KEY_OPENPOSE_PATH = "Settings_OpenPosePath";
    private const string KEY_VIOLA_PATH = "Settings_ViolaPath";

    private const string KEY_POSE_THRESHOLD = "Py_PoseThreshold";
    private const string KEY_POSE_WIDTH = "Py_PoseWidth";
    private const string KEY_POSE_HEIGHT = "Py_PoseHeight";
    private const string KEY_SHOW_TIME = "Py_ShowTime"; 
    private const string KEY_TM_MARGIN = "Py_TmMargin";
    private const string KEY_TM_SCALE = "Py_TmScale";
    private const string KEY_VIOLA_INTERVAL = "Py_ViolaInterval";
    private const string KEY_VJ_SCALE = "Py_VjScale";
    private const string KEY_VJ_NEIGHBORS = "Py_VjNeighbors";

    public static void SaveSettings(string pythonPath, string openPosePath, string violaPath)
    {
        PlayerPrefs.SetString(KEY_PYTHON_PATH, pythonPath);
        PlayerPrefs.SetString(KEY_OPENPOSE_PATH, openPosePath);
        PlayerPrefs.SetString(KEY_VIOLA_PATH, violaPath);
        PlayerPrefs.Save();
    }

    public static string GetPythonPath() => PlayerPrefs.GetString(KEY_PYTHON_PATH, "");
    public static string GetOpenPosePath() => PlayerPrefs.GetString(KEY_OPENPOSE_PATH, "");
    public static string GetViolaPath() => PlayerPrefs.GetString(KEY_VIOLA_PATH, "");
    public static bool HasSettings() => PlayerPrefs.HasKey(KEY_PYTHON_PATH);

    public static void SavePythonParams(float threshold, int w, int h, bool showTime, int margin, float tmScale, float vInterval, float vScale, int vNeighbors)
    {
        PlayerPrefs.SetFloat(KEY_POSE_THRESHOLD, threshold);
        PlayerPrefs.SetInt(KEY_POSE_WIDTH, w);
        PlayerPrefs.SetInt(KEY_POSE_HEIGHT, h);
        PlayerPrefs.SetInt(KEY_SHOW_TIME, showTime ? 1 : 0);
        PlayerPrefs.SetInt(KEY_TM_MARGIN, margin);
        PlayerPrefs.SetFloat(KEY_TM_SCALE, tmScale);
        PlayerPrefs.SetFloat(KEY_VIOLA_INTERVAL, vInterval);
        PlayerPrefs.SetFloat(KEY_VJ_SCALE, vScale);
        PlayerPrefs.SetInt(KEY_VJ_NEIGHBORS, vNeighbors);
        PlayerPrefs.Save();
    }

    public static float GetPoseThreshold() => PlayerPrefs.GetFloat(KEY_POSE_THRESHOLD, 0.1f);
    public static int GetPoseWidth() => PlayerPrefs.GetInt(KEY_POSE_WIDTH, 368);
    public static int GetPoseHeight() => PlayerPrefs.GetInt(KEY_POSE_HEIGHT, 368);
    public static bool GetShowTime() => PlayerPrefs.GetInt(KEY_SHOW_TIME, 0) == 1;
    public static int GetTmMargin() => PlayerPrefs.GetInt(KEY_TM_MARGIN, 40);
    public static float GetTmScale() => PlayerPrefs.GetFloat(KEY_TM_SCALE, 0.5f);
    public static float GetViolaInterval() => PlayerPrefs.GetFloat(KEY_VIOLA_INTERVAL, 0.5f);
    public static float GetVjScale() => PlayerPrefs.GetFloat(KEY_VJ_SCALE, 1.3f);
    public static int GetVjNeighbors() => PlayerPrefs.GetInt(KEY_VJ_NEIGHBORS, 5);
}
