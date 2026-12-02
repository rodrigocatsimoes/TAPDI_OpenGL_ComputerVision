using UnityEngine;

public class BoneCollisionDetector : MonoBehaviour
{
    public bool isSafe = false;
    private int safeZoneContactCount = 0;

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponent<SafeZone>() != null)
        {
            safeZoneContactCount++;
            isSafe = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<SafeZone>() != null)
        {
            safeZoneContactCount--;
            if (safeZoneContactCount <= 0)
            {
                safeZoneContactCount = 0;
                isSafe = false;
            }
        }
    }

    public void ResetState()
    {
        isSafe = false;
        safeZoneContactCount = 0;
    }
}