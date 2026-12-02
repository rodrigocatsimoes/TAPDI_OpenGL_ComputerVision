using UnityEngine;

[CreateAssetMenu(fileName = "NovaPose", menuName = "HoleInTheWall/Pose")]
public class PoseData : ScriptableObject
{
    public string poseName;
    // Guarda a dire��o de cada membro em rela��o ao Pesco�o
    public Vector3[] relativeDirections;
    // Guarda o racio de encolhimento (1.0 = esticado, 0.5 = dobrado/agachado)
    public float[] lengthRatios;
    // Guarda a altura do pescoço em relacao ao chao na gravacao
    public float rootHeight;
}