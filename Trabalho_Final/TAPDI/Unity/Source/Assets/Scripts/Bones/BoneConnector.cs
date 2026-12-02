using UnityEngine;

public class BoneConnector : MonoBehaviour
{
    public Transform startJoint;
    public Transform endJoint;
    public float boneThickness = 0.1f;
    public Material boneMaterial; // Opcional

    private CapsuleCollider capsule;

    void Start()
    {
        // 1. Cria a geometria (Mesh) no PRÓPRIO objeto
        if (!GetComponent<MeshFilter>())
        {
            // Cria um cilindro temporário só para roubar a forma dele
            GameObject temp = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Mesh mesh = temp.GetComponent<MeshFilter>().sharedMesh;
            Destroy(temp); // Deita fora o temporário

            // Aplica a forma a este objeto
            gameObject.AddComponent<MeshFilter>().mesh = mesh;
            MeshRenderer mr = gameObject.AddComponent<MeshRenderer>();

            if (boneMaterial != null) mr.material = boneMaterial;
        }

        // 2. Cria o colisor no PRÓPRIO objeto
        capsule = GetComponent<CapsuleCollider>();
        if (capsule == null)
            capsule = gameObject.AddComponent<CapsuleCollider>();

        // O cilindro da Unity é orientado no eixo Y, o colisor tem de ser igual
        capsule.direction = 1; // 0=X, 1=Y, 2=Z
    }

    void Update()
    {
        if (startJoint != null && endJoint != null)
        {
            // Posição: No meio dos dois pontos
            transform.position = (startJoint.position + endJoint.position) / 2;

            // Rotação: Apontar para o destino
            transform.LookAt(endJoint.position);
            // Corrigir a rotação porque o cilindro nasce "em pé"
            transform.Rotate(90, 0, 0);

            // Escala: Grossura no X/Z, Comprimento no Y
            float distance = Vector3.Distance(startJoint.position, endJoint.position);

            // Nota: O cilindro base tem 2m de altura, por isso dividimos a dist por 2
            transform.localScale = new Vector3(boneThickness, distance / 2, boneThickness);

            // O CapsuleCollider ajusta-se automaticamente à escala do Transform,
            // mas precisamos garantir que os valores base estão certos.
            capsule.radius = 0.5f;
            capsule.height = 2.0f;
        }
    }
}