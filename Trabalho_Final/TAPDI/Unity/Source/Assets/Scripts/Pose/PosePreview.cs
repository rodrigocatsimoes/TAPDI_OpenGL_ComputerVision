using UnityEngine;
using UnityEngine.UI;

public class PosePreview : MonoBehaviour
{
    [Header("UI Output")]
    public RawImage targetImage;

    [Header("Visual Settings")]
    public Color shapeColor = new Color(0f, 0.8f, 1f); // Azul Ciano
    public float thickness = 0.12f; // Grossura do tubo
    public Material limbMaterial; // <--- NOVO: Material base para os membros

    // Componentes internos
    private Camera previewCamera;
    private GameObject previewStage;
    private RenderTexture renderTexture;
    private Transform pivot;

    void Awake()
    {
        SetupPreviewStage();
    }

    void SetupPreviewStage()
    {
        // 1. Criar Render Texture (Simples, sem depth complexo)
        if (renderTexture == null)
        {
            renderTexture = new RenderTexture(512, 512, 16);
            renderTexture.Create();
        }

        if (targetImage != null)
        {
            targetImage.texture = renderTexture;
            targetImage.color = Color.white; 
        }

        // 2. Criar Palco (Longe para não ser visto)
        previewStage = new GameObject("PosePreviewStage");
        previewStage.transform.position = new Vector3(5000, 5000, 0); 

        pivot = new GameObject("ShapePivot").transform;
        pivot.SetParent(previewStage.transform);
        pivot.localPosition = Vector3.zero;

        // 3. Setup da Câmara
        GameObject camObj = new GameObject("PreviewCamera");
        camObj.transform.SetParent(previewStage.transform);
        // Posicionada para ver um humano de ~2m (Y=1.0) centrado
        camObj.transform.localPosition = new Vector3(0, 1.0f, -5.0f); 
        
        previewCamera = camObj.AddComponent<Camera>();
        previewCamera.targetTexture = renderTexture;
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = new Color(0, 0, 0, 0); // Fundo Transparente
        previewCamera.cullingMask = 1 << 0; // Default layer
        previewCamera.orthographic = true;
        previewCamera.orthographicSize = 1.8f; // Zoom para caber o corpo todo

        // 4. Luz Básica
        GameObject lightObj = new GameObject("PreviewLight");
        lightObj.transform.SetParent(previewStage.transform);
        Light l = lightObj.AddComponent<Light>();
        l.type = LightType.Directional;
        l.intensity = 1.0f;
        lightObj.transform.rotation = Quaternion.Euler(30, -30, 0);
    }

    public void ShowPose(PoseData pose, Vector3 anchorPos, GameManager.Limb[] limbs, float[] calibratedLimbLengths)
    {
        if (pivot == null) return;

        // Limpar pose anterior
        foreach (Transform child in pivot) Destroy(child.gameObject);

        if (pose == null) return;

        // --- 1. CALCULAR POSIÇÕES RELATIVAS ---
        Vector3[] calculatedPositions = new Vector3[limbs.Length];
        
        // Começa provisoriamente em (0,0,0) para o pescoço
        Vector3 tempRoot = Vector3.zero;

        for (int i = 0; i < pose.relativeDirections.Length; i++)
        {
            if (i >= limbs.Length) break;

            Vector3 targetDir = pose.relativeDirections[i];
            GameManager.Limb currentLimb = limbs[i];
            
            // Determinar Ponto de Inicio
            Vector3 startPos = tempRoot;
            if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < i)
            {
                startPos = calculatedPositions[currentLimb.parentIndex];
            }

            // Se for raiz/pescoço sem pai, mantém tempRoot
            if (targetDir == Vector3.zero || targetDir.sqrMagnitude < 0.001f)
            {
                calculatedPositions[i] = startPos;
                continue;
            }

            // Calcular Comprimento
            float limbLen = 0.5f; 
            if (calibratedLimbLengths != null && i < calibratedLimbLengths.Length && calibratedLimbLengths[i] > 0)
            {
                limbLen = calibratedLimbLengths[i];
                // Aplicar encolhimento da pose
                if (pose.lengthRatios != null && i < pose.lengthRatios.Length && pose.lengthRatios[i] > 0)
                {
                    limbLen *= pose.lengthRatios[i];
                }
            }

            // Calcular Ponto Final
            Vector3 endPos = startPos + (targetDir * limbLen);
            calculatedPositions[i] = endPos;
        }

        // --- 2. ENCONTRAR O CHÃO (Y MÍNIMO) ---
        float minY = tempRoot.y;
        foreach (Vector3 pos in calculatedPositions)
        {
            if (pos.y < minY) minY = pos.y;
        }

        // --- 3. DESENHAR AJUSTADO AO CHÃO ---
        // O offset eleva a pose para que o ponto mais baixo toque em Y=0
        Vector3 heightCorrection = new Vector3(0, -minY, 0);
        
        for (int i = 0; i < limbs.Length; i++)
        {
            GameManager.Limb currentLimb = limbs[i];
            
            // Determinar Ponto Inicial (Pai)
            Vector3 start;
            if (currentLimb.parentIndex == -1)
            {
                // Ligado ao Pescoço (Raiz)
                start = tempRoot + heightCorrection;
            }
            else if (currentLimb.parentIndex >= 0 && currentLimb.parentIndex < calculatedPositions.Length)
            {
                // Ligado a outro membro
                start = calculatedPositions[currentLimb.parentIndex] + heightCorrection;
            }
            else
            {
                // Índice inválido, ignora
                continue;
            }

            Vector3 end = calculatedPositions[i] + heightCorrection;

            // Só desenha se tiver comprimento visível
            if (Vector3.Distance(start, end) > 0.01f)
            {
                CreateCylinder(start, end);
            }
        }
    }

    void CreateCylinder(Vector3 start, Vector3 end)
    {
        GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cylinder.transform.SetParent(pivot);
        cylinder.transform.localPosition = (start + end) / 2f;
        
        Vector3 dir = (end - start);
        if (dir != Vector3.zero)
        {
            cylinder.transform.rotation = Quaternion.LookRotation(dir) * Quaternion.Euler(90, 0, 0);
        }
        
        float dist = dir.magnitude;
        // + 0.05f para fechar buraquinhos nas juntas
        cylinder.transform.localScale = new Vector3(thickness, dist * 0.5f + 0.05f, thickness);

        Renderer r = cylinder.GetComponent<Renderer>();
        
        if (limbMaterial != null)
        {
            r.material = new Material(limbMaterial); // Cria cópia para poder mudar cor
        }
        else
        {
            // Fallback perigoso mas tenta algo básico se o user esquecer
            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (shader) r.material = new Material(shader);
        }
        
        if (r.material != null)
            r.material.color = shapeColor;
        
        Destroy(cylinder.GetComponent<Collider>());
    }
}