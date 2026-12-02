using UnityEngine;
using System.Collections.Generic;

public class LimbProbes : MonoBehaviour
{
    public Transform startTransform;
    public Transform endTransform;
    public int probeCount = 10; // Aumentado de 5 para 10 (Mais resolução)
    public float probeRadius = 0.02f; // Reduzido de 0.05 para 0.02
    public bool debugVisually = false; // <--- NOVO

    private List<BoneCollisionDetector> probes = new List<BoneCollisionDetector>();
    private List<GameObject> probeObjs = new List<GameObject>();

    public void Initialize()
    {
        // Limpar antigos
        foreach (var p in probeObjs) Destroy(p);
        probes.Clear();
        probeObjs.Clear();

        for (int i = 0; i < probeCount; i++)
        {
            GameObject p = new GameObject($"Probe_{i}");
            p.transform.SetParent(this.transform);
            
            // Add Physics
            Rigidbody rb = p.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            SphereCollider sc = p.AddComponent<SphereCollider>();
            sc.isTrigger = true; // Trigger para nao colidir fisicamente
            sc.radius = probeRadius;

            // --- DEBUG VISUAL ---
            if (debugVisually)
            {
                GameObject sphereVisual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                sphereVisual.transform.parent = p.transform;
                sphereVisual.transform.localPosition = Vector3.zero;
                sphereVisual.transform.localScale = Vector3.one * (probeRadius * 2); // Diâmetro
                Destroy(sphereVisual.GetComponent<Collider>()); // Remove colisor extra
            }
            // --------------------

            BoneCollisionDetector bcd = p.AddComponent<BoneCollisionDetector>();
            probes.Add(bcd);
            probeObjs.Add(p);
        }
    }

    void LateUpdate()
    {
        if (startTransform == null || endTransform == null || probes.Count == 0) return;

        for (int i = 0; i < probes.Count; i++)
        {
            float t = (float)i / (probeCount - 1);
            // Se probeCount == 1, t=0. Se > 1, distribui.
            if (probeCount == 1) t = 0.5f;

            Vector3 pos = Vector3.Lerp(startTransform.position, endTransform.position, t);
            probeObjs[i].transform.position = pos;
        }
    }

    public float GetSafePercentage()
    {
        if (probes.Count == 0) return 0f;

        int safe = 0;
        foreach (var p in probes)
        {
            if (p.isSafe) safe++;
        }
        return (float)safe / probes.Count;
    }

    public void ResetProbes()
    {
        foreach (var p in probes)
        {
            if (p != null) p.ResetState();
        }
    }
}