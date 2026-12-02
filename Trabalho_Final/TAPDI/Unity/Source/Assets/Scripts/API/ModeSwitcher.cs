using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ModeSwitcher : MonoBehaviour
{
    [Header("UI Menu")]
    public GameObject menuCanvas; 
    public GameObject debugRawImage; 
    
    [Header("Buttons")]
    public Button btnPlay; 
    public Button btnOpenPose;
    public Button btnViolaJones;
    public Button btnSettings;
    public Button btnCredits;
    public Button btnQuit;
    public Button btnBack; 

    [Header("UI Panels")]
    public SettingsMenuUI settingsUI;
    public GameObject creditsPanel;

    [Header("Game Scene")]
    public string playSceneName = "SampleScene"; 

    [Header("Managers")]
    public GameObject openPoseManager;   
    public GameObject violaJonesManager; 

    void Start()
    {
        if (menuCanvas) menuCanvas.SetActive(true);
        if (debugRawImage) debugRawImage.SetActive(false);
        if (openPoseManager) openPoseManager.SetActive(false);
        if (violaJonesManager) violaJonesManager.SetActive(false);
        if (creditsPanel) creditsPanel.SetActive(false);

        if (btnBack)
        {
            btnBack.onClick.AddListener(ReturnToMenu);
            btnBack.gameObject.SetActive(false);
        }

        if (btnPlay)
            btnPlay.onClick.AddListener(() => {
                Debug.Log($"Loading Scene: {playSceneName}");
                SceneManager.LoadScene(playSceneName);
            });

        if (btnOpenPose) 
            btnOpenPose.onClick.AddListener(() => StartMode(openPoseManager));

        if (btnViolaJones) 
            btnViolaJones.onClick.AddListener(() => StartMode(violaJonesManager));

        if (btnSettings && settingsUI)
            btnSettings.onClick.AddListener(() => settingsUI.OpenSettings());

        if (btnCredits)
            btnCredits.onClick.AddListener(OpenCredits);

        if (btnQuit)
            btnQuit.onClick.AddListener(QuitGame);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (menuCanvas != null && !menuCanvas.activeSelf)
            {
                ReturnToMenu();
            }
        }
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game Requested");
        Application.Quit();
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void OpenCredits()
    {
        if (creditsPanel) creditsPanel.SetActive(true);
        if (menuCanvas) menuCanvas.SetActive(false);
    }

    public void CloseCredits()
    {
        if (creditsPanel) creditsPanel.SetActive(false);
        if (menuCanvas) menuCanvas.SetActive(true);
    }

    void StartMode(GameObject managerToActivate)
    {
        if (menuCanvas) menuCanvas.SetActive(false);
        if (debugRawImage) debugRawImage.SetActive(true);
        if (btnBack) btnBack.gameObject.SetActive(true);

        if (managerToActivate) 
        {
            managerToActivate.SetActive(true);
            Debug.Log($"Mode Started: {managerToActivate.name}");
        }
    }
    
    public void ReturnToMenu()
    {
        if (openPoseManager) openPoseManager.SetActive(false);
        if (violaJonesManager) violaJonesManager.SetActive(false);
        
        if (debugRawImage)
        {
            RawImage img = debugRawImage.GetComponent<RawImage>();
            if (img) img.texture = null;
            debugRawImage.SetActive(false);
        }
        
        if (btnBack) btnBack.gameObject.SetActive(false);
        if (settingsUI) settingsUI.gameObject.SetActive(false);
        if (creditsPanel) creditsPanel.SetActive(false);
        if (menuCanvas) menuCanvas.SetActive(true);
    }
}
