using UnityEngine;
using System.Diagnostics;
using System.IO;
using Debug = UnityEngine.Debug;

public class OpenPoseLauncher : MonoBehaviour
{
    public enum ScriptType
    {
        OpenPose,
        ViolaJones,
        Custom
    }

    [Header("Settings Configuration")]
    public ScriptType scriptType = ScriptType.OpenPose;

    [Header("Fallback Configuration")]
    public string pythonExecutablePath = "python"; 
    public string scriptRelativePath = "Assets/Python/sender.py";

    [Header("Options")]
    public bool showConsoleWindow = false; 
    public bool startOnEnabled = true;

    private Process pythonProcess;

    void OnEnable()
    {
        if (startOnEnabled)
        {
            StartPython();
        }
    }

    void OnDisable()
    {
        KillPython();
    }

    [ContextMenu("Start Python")]
    public void StartPython()
    {
        string targetScript = scriptRelativePath;
        string targetPython = pythonExecutablePath;

        if (GameSettings.HasSettings())
        {
            string savedPython = GameSettings.GetPythonPath();
            if (!string.IsNullOrEmpty(savedPython)) targetPython = savedPython;

            if (scriptType == ScriptType.OpenPose)
            {
                string savedPath = GameSettings.GetOpenPosePath();
                if (!string.IsNullOrEmpty(savedPath)) targetScript = savedPath;
            }
            else if (scriptType == ScriptType.ViolaJones)
            {
                string savedPath = GameSettings.GetViolaPath();
                if (!string.IsNullOrEmpty(savedPath)) targetScript = savedPath;
            }
        }

        StartScript(targetScript, targetPython);
    }

    public void StartDebugOpenPose()
    {
        scriptType = ScriptType.OpenPose;
        StartPython();
    }

    public void StartDebugViolaJones()
    {
        scriptType = ScriptType.ViolaJones;
        StartPython();
    }

    public void StartScript(string scriptName, string pythonPathOverride = "")
    {
        if (pythonProcess != null && !pythonProcess.HasExited)
        {
            KillPython();
        }

        string finalPythonPath = string.IsNullOrEmpty(pythonPathOverride) ? pythonExecutablePath : pythonPathOverride;
        string finalScriptPath = scriptName;

        if (!Application.isEditor && !Path.IsPathRooted(finalScriptPath))
        {
            finalPythonPath = Path.Combine(Application.streamingAssetsPath, "PythonRuntime", "python.exe");
            string fileName = Path.GetFileName(scriptName);
            finalScriptPath = Path.Combine(Application.streamingAssetsPath, "Python", fileName);
        }
        else if (Application.isEditor && !Path.IsPathRooted(finalScriptPath))
        {
            finalScriptPath = Path.GetFullPath(Path.Combine(Application.dataPath, "../", scriptName));
        }

        if (!File.Exists(finalScriptPath))
        {
             Debug.LogError($"Script not found: {finalScriptPath}");
             return;
        }

        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = finalPythonPath;
        
        string args = $"{finalScriptPath}" ;
        if (!showConsoleWindow) args += " --no-gui"; 
        
        startInfo.Arguments = args;
        startInfo.WorkingDirectory = Path.GetDirectoryName(finalScriptPath);

        if (showConsoleWindow)
        {
            startInfo.UseShellExecute = true;
            startInfo.CreateNoWindow = false;
        }
        else
        {
            startInfo.UseShellExecute = false;
            startInfo.RedirectStandardOutput = true;
            startInfo.RedirectStandardError = true;
            startInfo.CreateNoWindow = true;
        }

        try
        {
            pythonProcess = new Process();
            pythonProcess.StartInfo = startInfo;

            if (!showConsoleWindow)
            {
                pythonProcess.OutputDataReceived += (sender, argsData) => 
                { 
                    if (!string.IsNullOrEmpty(argsData.Data)) Debug.Log($"[Python]: {argsData.Data}"); 
                };
                pythonProcess.ErrorDataReceived += (sender, argsData) => 
                { 
                    if (!string.IsNullOrEmpty(argsData.Data)) Debug.LogError($"[Python Error]: {argsData.Data}"); 
                };
            }

            pythonProcess.Start();

            if (!showConsoleWindow)
            {
                pythonProcess.BeginOutputReadLine();
                pythonProcess.BeginErrorReadLine();
            }

            Debug.Log($"Python started ({scriptType})! PID: {pythonProcess.Id}\nScript: {finalScriptPath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to start Python: {e.Message}\nPath: {finalPythonPath}");
        }
    }

    void OnApplicationQuit()
    {
        KillPython();
    }

    void OnDestroy()
    {
        KillPython();
    }

    void KillPython()
    {
        if (pythonProcess != null && !pythonProcess.HasExited)
        {
            try
            {
                pythonProcess.Kill();
                pythonProcess.WaitForExit();
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Error killing Python: {e.Message}");
            }
            finally
            {
                pythonProcess = null;
            }
        }
    }
}
