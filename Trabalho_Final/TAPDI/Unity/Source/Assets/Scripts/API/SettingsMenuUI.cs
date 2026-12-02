using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class SettingsMenuUI : MonoBehaviour
{
    [Header("Paths")]
    public TMP_InputField inputPythonPath;
    public TMP_InputField inputOpenPosePath;
    public TMP_InputField inputViolaPath;

    [Header("Python Parameters")]
    public TMP_InputField inputThreshold;     
    public TMP_InputField inputResWidth;      
    public TMP_InputField inputResHeight;     
    public Toggle toggleShowTime;             
    public TMP_InputField inputTmMargin;      
    public TMP_InputField inputTmScale;       
    public TMP_InputField inputViolaInterval; 
    public TMP_InputField inputVjScale;       
    public TMP_InputField inputVjNeighbors;   

    [Header("Buttons")]
    public Button btnBrowsePython;
    public Button btnBrowseOpenPose;
    public Button btnBrowseViola;
    public Button btnSave;
    public Button btnBack;
    
    [Header("Panels")]
    public GameObject settingsPanel; 
    public GameObject mainMenuPanel; 

    void Start()
    {
        SetupInput(inputPythonPath, TMP_InputField.ContentType.Standard);
        SetupInput(inputOpenPosePath, TMP_InputField.ContentType.Standard);
        SetupInput(inputViolaPath, TMP_InputField.ContentType.Standard);

        SetupInput(inputThreshold, TMP_InputField.ContentType.DecimalNumber);
        SetupInput(inputResWidth, TMP_InputField.ContentType.IntegerNumber);
        SetupInput(inputResHeight, TMP_InputField.ContentType.IntegerNumber);
        SetupInput(inputTmMargin, TMP_InputField.ContentType.IntegerNumber);
        SetupInput(inputTmScale, TMP_InputField.ContentType.DecimalNumber);
        SetupInput(inputViolaInterval, TMP_InputField.ContentType.DecimalNumber);
        SetupInput(inputVjScale, TMP_InputField.ContentType.DecimalNumber);
        SetupInput(inputVjNeighbors, TMP_InputField.ContentType.IntegerNumber);

        LoadValues();

        if (btnSave) btnSave.onClick.AddListener(SaveValues);
        if (btnBack) btnBack.onClick.AddListener(CloseSettings);
        
        if (btnBrowsePython) btnBrowsePython.onClick.AddListener(() => BrowseFile("Select Python", "Executables\0*.exe\0", inputPythonPath));
        if (btnBrowseOpenPose) btnBrowseOpenPose.onClick.AddListener(() => BrowseFile("Select OpenPose", "Python\0*.py\0", inputOpenPosePath));
        if (btnBrowseViola) btnBrowseViola.onClick.AddListener(() => BrowseFile("Select Viola", "Python\0*.py\0", inputViolaPath));
    }

    void SetupInput(TMP_InputField input, TMP_InputField.ContentType type)
    {
        if (input == null) return;
        
        input.lineType = TMP_InputField.LineType.SingleLine;
        input.richText = false;

        if (type == TMP_InputField.ContentType.DecimalNumber)
        {
            // Para decimais, usamos Standard mas filtramos manualmente para permitir . e ,
            input.contentType = TMP_InputField.ContentType.Standard;
            input.onValidateInput = (string text, int charIndex, char addedChar) =>
            {
                if (char.IsDigit(addedChar) || addedChar == '.' || addedChar == ',') return addedChar;
                return '\0';
            };
        }
        else
        {
            input.contentType = type;
        }
        
        if (type == TMP_InputField.ContentType.Standard)
            input.onEndEdit.AddListener((val) => input.text = SanitizePath(val));
    }

    void BrowseFile(string title, string filter, TMP_InputField targetInput)
    {
        string path = WindowsFileBrowser.OpenFile(title, filter);
        if (!string.IsNullOrEmpty(path) && targetInput) targetInput.text = SanitizePath(path);
    }

    void LoadValues()
    {
        if (inputPythonPath) inputPythonPath.text = GameSettings.GetPythonPath();
        if (inputOpenPosePath) inputOpenPosePath.text = GameSettings.GetOpenPosePath();
        if (inputViolaPath) inputViolaPath.text = GameSettings.GetViolaPath();

        System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;

        if (inputThreshold) inputThreshold.text = GameSettings.GetPoseThreshold().ToString("0.00", inv);
        if (inputResWidth) inputResWidth.text = GameSettings.GetPoseWidth().ToString();
        if (inputResHeight) inputResHeight.text = GameSettings.GetPoseHeight().ToString();
        if (toggleShowTime) toggleShowTime.isOn = GameSettings.GetShowTime();
        if (inputTmMargin) inputTmMargin.text = GameSettings.GetTmMargin().ToString();
        if (inputTmScale) inputTmScale.text = GameSettings.GetTmScale().ToString("0.00", inv);
        if (inputViolaInterval) inputViolaInterval.text = GameSettings.GetViolaInterval().ToString("0.00", inv);
        if (inputVjScale) inputVjScale.text = GameSettings.GetVjScale().ToString("0.00", inv);
        if (inputVjNeighbors) inputVjNeighbors.text = GameSettings.GetVjNeighbors().ToString();
    }

    public void SaveValues()
    {
        GameSettings.SaveSettings(inputPythonPath.text, inputOpenPosePath.text, inputViolaPath.text);

        GameSettings.SavePythonParams(
            ParseFloat(inputThreshold, 0.1f),
            ParseInt(inputResWidth, 368),
            ParseInt(inputResHeight, 368),
            toggleShowTime ? toggleShowTime.isOn : false,
            ParseInt(inputTmMargin, 40),
            ParseFloat(inputTmScale, 0.5f),
            ParseFloat(inputViolaInterval, 0.5f),
            ParseFloat(inputVjScale, 1.3f),
            ParseInt(inputVjNeighbors, 5)
        );
        
        if (inputPythonPath && inputPythonPath.placeholder) 
            inputPythonPath.placeholder.GetComponent<TMP_Text>().text = "Saved!";
    }

    private float ParseFloat(TMP_InputField input, float def)
    {
        if (input == null || string.IsNullOrEmpty(input.text)) return def;
        string sanitized = input.text.Replace(',', '.');
        if (float.TryParse(sanitized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out float res))
            return res;
        return def;
    }

    private int ParseInt(TMP_InputField input, int def)
    {
        if (input == null || string.IsNullOrEmpty(input.text)) return def;
        int.TryParse(input.text, out int res);
        return res;
    }

    private string SanitizePath(string raw) => raw.Replace('\\', '/').Trim();

    public void OpenSettings() { settingsPanel.SetActive(true); mainMenuPanel.SetActive(false); }
    public void CloseSettings() { settingsPanel.SetActive(false); mainMenuPanel.SetActive(true); }
}
