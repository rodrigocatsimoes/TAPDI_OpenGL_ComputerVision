using UnityEngine;
using System.Collections.Generic;

public class IngameDebugConsole : MonoBehaviour
{
    struct Log
    {
        public string message;
        public string stackTrace;
        public LogType type;
    }

    private List<Log> logs = new List<Log>();
    public bool show = true;
    Vector2 scrollPos;

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }

    void HandleLog(string message, string stackTrace, LogType type)
    {
        logs.Add(new Log { message = message, stackTrace = stackTrace, type = type });
        // Mantem apenas os ultimos 50 logs
        if (logs.Count > 50) logs.RemoveAt(0);
    }

    void OnGUI()
    {
        if (!show) return;

        GUILayout.BeginArea(new Rect(10, 10, Screen.width - 20, Screen.height / 2));
        scrollPos = GUILayout.BeginScrollView(scrollPos, "box");

        foreach (var log in logs)
        {
            GUI.contentColor = log.type == LogType.Error || log.type == LogType.Exception ? Color.red : 
                               log.type == LogType.Warning ? Color.yellow : Color.white;
            
            GUILayout.Label(log.message);
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    void Update()
    {
        // Toggle com F1
        if (Input.GetKeyDown(KeyCode.F1)) show = !show;
    }
}