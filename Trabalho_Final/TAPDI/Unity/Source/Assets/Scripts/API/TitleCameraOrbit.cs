using UnityEngine;

public class TitleCameraOrbit : MonoBehaviour
{
    [Header("Orbit Settings")]
    public Vector3 targetPoint = Vector3.zero;
    public float rotationSpeed = 10f;
    public float distance = 15f;
    public float height = 5f;

    private float currentAngle = 0f;

    void Start()
    {
        // Se a camera ja estiver posicionada, podemos calcular a distancia inicial
        // Mas para o menu, usar os valores do Inspector e mais facil de ajustar.
    }

    void LateUpdate()
    {
        // Incrementa o angulo baseado no tempo
        currentAngle += rotationSpeed * Time.deltaTime;

        // Calcula a nova posicao em circulo (Trig)
        float x = Mathf.Cos(currentAngle * Mathf.Deg2Rad) * distance;
        float z = Mathf.Sin(currentAngle * Mathf.Deg2Rad) * distance;

        // Aplica a posicao com a altura desejada
        transform.position = new Vector3(x, height, z) + targetPoint;

        // Faz a camera olhar sempre para o ponto central
        transform.LookAt(targetPoint);
    }
}
