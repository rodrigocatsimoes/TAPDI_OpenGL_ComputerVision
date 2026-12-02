using UnityEngine;
using UnityEngine.UI;

public class DebugMenuUI : MonoBehaviour
{
    public OpenPoseLauncher launcher;
    
    // Arrastar os botões no Inspector
    public Button btnPlay;
    public Button btnDebugOpenPose;
    public Button btnDebugViolaJones;

    void Start()
    {
        if (launcher == null)
            launcher = FindObjectOfType<OpenPoseLauncher>();

        if (btnPlay) 
            btnPlay.onClick.AddListener(() => launcher.StartPython()); // Arranca o default (sender_video.py)

        if (btnDebugOpenPose) 
            btnDebugOpenPose.onClick.AddListener(() => launcher.StartDebugOpenPose());

        if (btnDebugViolaJones) 
            btnDebugViolaJones.onClick.AddListener(() => launcher.StartDebugViolaJones());
    }
}
