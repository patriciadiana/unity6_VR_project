using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class SnapPieces : MonoBehaviour
{
    public float snapOffset = 0.25f;

    public Transform scatterArea;
    public Vector2 scatterExtents = new Vector2(0.45f, 0.2f);
    public bool randomizeRotation = true;

    public AudioClip grabClip;
    public AudioClip snapClip;

    private Vector3 rightPosition;
    private Quaternion initialRotation;
    private Vector3 solvedVisualCenter;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private AudioSource audioSource;
    private bool snapped = false;

    void Awake()
    {
        rb = GetComponentInChildren<Rigidbody>();
        grabInteractable = GetComponentInChildren<XRGrabInteractable>();
    }

    void Start()
    {
        rightPosition = transform.position;
        initialRotation = transform.rotation;
        solvedVisualCenter = GetVisualCenter();

        if (grabInteractable != null)
            grabInteractable.throwOnDetach = false;

        if (rb != null)
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        if (grabClip != null || snapClip != null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.playOnAwake = false;
        }

        if (scatterArea != null)
        {
            Vector3 center = scatterArea.position;
            Vector3 scatterPos = center + new Vector3(
                Random.Range(-scatterExtents.x, scatterExtents.x),
                0f,
                Random.Range(-scatterExtents.y, scatterExtents.y)
            );

            Quaternion scatterRot = initialRotation;
            if (randomizeRotation)
            {
                float randomY = 90f * Random.Range(0, 4);
                scatterRot = Quaternion.Euler(
                    initialRotation.eulerAngles.x,
                    randomY,
                    initialRotation.eulerAngles.z
                );
            }

            transform.SetPositionAndRotation(scatterPos, scatterRot);

            if (rb != null)
            {
                rb.isKinematic = false;
                rb.useGravity = true;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;
                rb.position = scatterPos;
                rb.rotation = scatterRot;
            }
        }
    }

    Vector3 GetVisualCenter()
    {
        Renderer[] rends = GetComponentsInChildren<Renderer>();
        if (rends.Length == 0) return transform.position;

        Bounds b = rends[0].bounds;
        for (int i = 1; i < rends.Length; i++)
            b.Encapsulate(rends[i].bounds);
        return b.center;
    }

    void OnEnable()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.AddListener(OnGrabbed);
    }

    void OnDisable()
    {
        if (grabInteractable != null)
            grabInteractable.selectEntered.RemoveListener(OnGrabbed);
    }

    private void OnGrabbed(SelectEnterEventArgs args)
    {
        if (snapped) return;
        if (audioSource != null && grabClip != null)
            audioSource.PlayOneShot(grabClip);
    }

    void Update()
    {
        if (snapped) return;
        if (grabInteractable != null && grabInteractable.isSelected) return;

        float dist = Vector3.Distance(GetVisualCenter(), solvedVisualCenter);
        if (dist <= snapOffset)
            SnapInPlace();
    }

    private void SnapInPlace()
    {
        snapped = true;

        foreach (var col in GetComponentsInChildren<Collider>(true))
            col.enabled = false;

        foreach (var body in GetComponentsInChildren<Rigidbody>(true))
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
            body.isKinematic = true;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.None;
        }

        transform.SetPositionAndRotation(rightPosition, initialRotation);

        if (grabInteractable != null) grabInteractable.enabled = false;

        if (audioSource != null && snapClip != null)
            audioSource.PlayOneShot(snapClip);

        if (PuzzleManager.Instance != null)
            PuzzleManager.Instance.OnPieceSnapped(this);
    }

    public bool IsPiecePlaced() => snapped;
}