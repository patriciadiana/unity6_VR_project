using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DoorLock : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private XRGrabInteractable grabInteractable;
    [SerializeField] private Rigidbody doorRigidbody;
    [SerializeField] private Transform rotationRoot;

    [Header("Settings")]
    [SerializeField] private float closeDuration = 0.3f;
    [SerializeField] private Quaternion closedLocalRotation = Quaternion.identity;

    private bool isLocked;
    private bool initialKinematic;
    private Joint[] joints;
    private Rigidbody[] originalConnectedBodies;

    void Awake()
    {
        if (grabInteractable == null) grabInteractable = GetComponent<XRGrabInteractable>();
        if (doorRigidbody == null) doorRigidbody = GetComponent<Rigidbody>();
        if (rotationRoot == null) rotationRoot = transform;

        joints = rotationRoot.GetComponents<Joint>();
        originalConnectedBodies = new Rigidbody[joints.Length];
        for (int i = 0; i < joints.Length; i++)
            originalConnectedBodies[i] = joints[i].connectedBody;

        if (doorRigidbody != null) initialKinematic = doorRigidbody.isKinematic;

        Debug.Log($"[DoorLock] rotationRoot='{rotationRoot.name}', " +
                  $"closedRot={closedLocalRotation.eulerAngles}", this);
    }

    public void Lock()
    {
        if (isLocked) return;
        isLocked = true;

        Debug.Log("Door Locked");

        ForceRelease();
        if (grabInteractable != null) grabInteractable.enabled = false;

        StartCoroutine(CloseThenFreeze());
    }

    public void Unlock()
    {
        isLocked = false;
        if (grabInteractable != null) grabInteractable.enabled = true;
        if (doorRigidbody != null) doorRigidbody.isKinematic = initialKinematic;
        SetJointsEnabled(true);
    }

    void ForceRelease()
    {
        if (grabInteractable == null) return;
        var manager = grabInteractable.interactionManager;
        if (manager == null) return;
        var selecting = new List<IXRSelectInteractor>(grabInteractable.interactorsSelecting);
        foreach (var interactor in selecting)
            manager.SelectExit(interactor, grabInteractable);
    }

    IEnumerator CloseThenFreeze()
    {
        SetJointsEnabled(false);

        if (doorRigidbody != null)
        {
            doorRigidbody.isKinematic = true;
            doorRigidbody.linearVelocity = Vector3.zero;
            doorRigidbody.angularVelocity = Vector3.zero;
        }

        Quaternion start = rotationRoot.localRotation;
        float t = 0f;
        while (t < 1f)
        {
            if (doorRigidbody != null && !doorRigidbody.isKinematic)
                doorRigidbody.isKinematic = true;

            t += Time.deltaTime / Mathf.Max(closeDuration, 0.0001f);
            rotationRoot.localRotation = Quaternion.Slerp(
                start, closedLocalRotation, Mathf.SmoothStep(0f, 1f, t));
            yield return null;
        }
        rotationRoot.localRotation = closedLocalRotation;

        if (doorRigidbody != null)
        {
            doorRigidbody.isKinematic = true;
            doorRigidbody.linearVelocity = Vector3.zero;
            doorRigidbody.angularVelocity = Vector3.zero;
        }
    }

    void SetJointsEnabled(bool enable)
    {
        if (joints == null) return;
        for (int i = 0; i < joints.Length; i++)
        {
            if (joints[i] == null) continue;

            if (enable)
            {
                joints[i].connectedBody = originalConnectedBodies[i];
            }
            else
            {
                joints[i].connectedBody = null;
            }
        }
    }
}