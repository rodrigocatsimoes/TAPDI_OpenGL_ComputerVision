using UnityEngine;
using System.Collections.Generic;

public class SkeletonBuilder : MonoBehaviour
{
    public GameObject bonePrefab; // O teu prefab vazio com o script
    public OpenPoseReceiver receiver;

    // Estrutura simples para definir quem liga a quem e a grossura
    private struct BoneDef
    {
        public string A;
        public string B;
        public float width;
        public BoneDef(string a, string b, float w) { A = a; B = b; width = w; }
    }

    void Start()
    {
        // 1. Define a lista de ossos que queremos criar
        List<BoneDef> bones = new List<BoneDef>();

        // Tronco (Mais grosso)
        bones.Add(new BoneDef("Neck", "Shoulder_R", 0.15f));
        bones.Add(new BoneDef("Neck", "Shoulder_L", 0.15f));
        bones.Add(new BoneDef("Neck", "Leg_R", 0.15f));
        bones.Add(new BoneDef("Neck", "Leg_L", 0.15f));
        bones.Add(new BoneDef("Neck", "Nose", 0.25f)); // Cabeça

        // Braços (Médio -> Fino)
        bones.Add(new BoneDef("Shoulder_R", "Elbow_R", 0.12f));
        bones.Add(new BoneDef("Elbow_R", "Hand_R", 0.08f));
        bones.Add(new BoneDef("Shoulder_L", "Elbow_L", 0.12f));
        bones.Add(new BoneDef("Elbow_L", "Hand_L", 0.08f));

        // Pernas (Grosso -> Médio)
        bones.Add(new BoneDef("Leg_R", "Knee_R", 0.18f));
        bones.Add(new BoneDef("Knee_R", "Foot_R", 0.12f));
        bones.Add(new BoneDef("Leg_L", "Knee_L", 0.18f));
        bones.Add(new BoneDef("Knee_L", "Foot_L", 0.12f));

        // 2. Criar um pai para não sujar a hierarquia
        GameObject parentObj = new GameObject("Skeleton_Physics");
        parentObj.transform.parent = transform;

        // 3. Gerar cada osso
        foreach (var b in bones)
        {
            Transform jointA = FindJoint(b.A);
            Transform jointB = FindJoint(b.B);

            if (jointA && jointB)
            {
                // Instancia o Prefab (que está vazio, só tem o script)
                GameObject newBone = Instantiate(bonePrefab, parentObj.transform);
                newBone.name = $"Bone_{b.A}_{b.B}"; // Dá nome para organizares

                // Configura o script
                BoneConnector con = newBone.GetComponent<BoneConnector>();
                con.startJoint = jointA;
                con.endJoint = jointB;
                con.boneThickness = b.width;

                // O Start() do BoneConnector vai rodar a seguir e criar a Mesh neste objeto
            }
        }
    }

    Transform FindJoint(string name)
    {
        foreach (Transform t in receiver.bodyJoints)
            if (t != null && t.name == name) return t;
        return null;
    }
}