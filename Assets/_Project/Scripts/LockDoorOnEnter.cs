using UnityEngine;
using Unity.XR.CoreUtils;

public class LockDoorOnEnter : MonoBehaviour
{
    [SerializeField] private DoorLock doorLock;
    [SerializeField] private bool lockOnce = true;

    private bool hasLocked;

    void OnTriggerEnter(Collider other)
    {
        if (lockOnce && hasLocked) return;

        if (other.GetComponentInParent<XROrigin>() == null) return;

        hasLocked = true;
        doorLock.Lock();
    }
}