using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public enum CameraMode { Cinematic, ThirdPerson, FirstPerson }

    [Header("Configuration")]
    public Camera mainCamera;
    public CameraMode currentMode = CameraMode.Cinematic;
    public float smoothSpeed = 5.0f;

    [Header("Targets (Drag from Player)")]
    public Transform cinematicTarget; 
    public Transform noseTarget; 
    public Transform neckTarget; 

    [Header("Third Person (TPS)")]
    public Vector3 tpsOffset = new Vector3(0, 1.5f, -4.0f); 
    public Vector3 tpsLookAtOffset = Vector3.zero; 

    [Header("First Person (FPS)")]
    public Vector3 fpsOffset = new Vector3(0, 0, 0.15f); 

    private Vector3 cinematicPosition;
    private Quaternion cinematicRotation;

    void Start()
    {
        if (mainCamera == null) mainCamera = Camera.main;

        if (mainCamera != null)
        {
            cinematicPosition = mainCamera.transform.position;
            cinematicRotation = mainCamera.transform.rotation;
        }
    }

    void Update()
    {
        // Keyboard Input
        if (Input.GetKeyDown(KeyCode.Alpha1)) SwitchMode(CameraMode.Cinematic);
        if (Input.GetKeyDown(KeyCode.Alpha2)) SwitchMode(CameraMode.ThirdPerson);
        if (Input.GetKeyDown(KeyCode.Alpha3)) SwitchMode(CameraMode.FirstPerson);

        // Mouse Scroll Input
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0)
        {
            int modeCount = System.Enum.GetValues(typeof(CameraMode)).Length;
            int nextMode = (int)currentMode;

            if (scroll > 0) nextMode = (nextMode + 1) % modeCount;
            else nextMode = (nextMode - 1 + modeCount) % modeCount;

            SwitchMode((CameraMode)nextMode);
        }
    }

    void LateUpdate()
    {
        if (mainCamera == null) return;

        switch (currentMode)
        {
            case CameraMode.Cinematic:
                if (cinematicTarget != null)
                {
                    mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, cinematicTarget.position, Time.deltaTime * smoothSpeed);
                    mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, cinematicTarget.rotation, Time.deltaTime * smoothSpeed);
                }
                else
                {
                    mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, cinematicPosition, Time.deltaTime * smoothSpeed);
                    mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, cinematicRotation, Time.deltaTime * smoothSpeed);
                }
                break;

            case CameraMode.ThirdPerson:
                if (neckTarget != null)
                {
                    Vector3 desiredPos = neckTarget.position + tpsOffset;
                    mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desiredPos, Time.deltaTime * smoothSpeed);

                    Vector3 lookTarget = neckTarget.position + tpsLookAtOffset;
                    Quaternion targetRot = Quaternion.LookRotation(lookTarget - mainCamera.transform.position);
                    mainCamera.transform.rotation = Quaternion.Slerp(mainCamera.transform.rotation, targetRot, Time.deltaTime * smoothSpeed);
                }
                break;

            case CameraMode.FirstPerson:
                if (noseTarget != null)
                {
                    Vector3 desiredPos = noseTarget.TransformPoint(fpsOffset);
                    mainCamera.transform.position = Vector3.Lerp(mainCamera.transform.position, desiredPos, Time.deltaTime * 10f);
                    mainCamera.transform.rotation = Quaternion.Lerp(mainCamera.transform.rotation, Quaternion.identity, Time.deltaTime * 5f); 
                }
                break;
        }
    }

    public void SwitchMode(CameraMode mode)
    {
        currentMode = mode;
        Debug.Log("Camera Mode: " + mode);
    }
}
