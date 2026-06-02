using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.Events;

public class VRKnob : MonoBehaviour
{
    public enum KnobType
    {
        ContinuousClamp,
        SteppedSnap
    }

    [Header("References")]
    [SerializeField] private Transform rotatingMesh;
    [SerializeField] private Transform rotationReference;

    [Header("Type")]
    public KnobType knobType = KnobType.ContinuousClamp;

    [Header("Stepped Settings")]
    public float[] snapAngles;
    public int currentStep;

    [Header("Angle Limits")]
    public float minAngle = -90f;
    public float maxAngle = 90f;

    [Header("Runtime")]
    public float currentAngle;

    [Range(0f, 1f)]
    public float normalizedValue;

    [Header("Events (UI Slider Style)")]
    public UnityEvent<float> OnValueChanged;
    public UnityEvent<int> OnStepChanged;

    private XRGrabInteractable grab;
    private Rigidbody rb;
    private IXRSelectInteractor interactor;

    private Vector3 previousHandLocal;
    private bool pendingGrab;
    private Quaternion baseRotation;

    private Transform lockedParent;
    private Vector3 lockedLocalPosition;
    private Quaternion lockedLocalRotation;
    private Vector3 lockedLocalScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
            rb = gameObject.AddComponent<Rigidbody>();

        rb.isKinematic = true;
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.None;
        rb.constraints = RigidbodyConstraints.FreezeAll;

        grab = GetComponent<XRGrabInteractable>();

        grab.trackPosition = false;
        grab.trackRotation = false;
        grab.throwOnDetach = false;
        grab.useDynamicAttach = false;
        grab.movementType = XRBaseInteractable.MovementType.Kinematic;
        grab.retainTransformParent = true;

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);

        baseRotation = rotatingMesh.localRotation;

        lockedParent = transform.parent;
        lockedLocalPosition = transform.localPosition;
        lockedLocalRotation = transform.localRotation;
        lockedLocalScale = transform.localScale;
    }

    void OnDestroy()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        interactor = args.interactorObject;
        pendingGrab = true;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        interactor = null;

        if (knobType == KnobType.SteppedSnap)
            SnapToStep();
    }

    void Update()
    {
        if (interactor == null)
            return;

        Transform hand = ((MonoBehaviour)interactor).transform;
        Vector3 handLocal = rotationReference.InverseTransformPoint(hand.position);

        if (pendingGrab)
        {
            previousHandLocal = handLocal;
            pendingGrab = false;
            return;
        }

        float previousAngle = Mathf.Atan2(previousHandLocal.x, previousHandLocal.z) * Mathf.Rad2Deg;
        float currentHandAngle = Mathf.Atan2(handLocal.x, handLocal.z) * Mathf.Rad2Deg;

        float delta = Mathf.DeltaAngle(previousAngle, currentHandAngle);

        currentAngle += delta;

        if (knobType == KnobType.ContinuousClamp)
        {
            currentAngle = Mathf.Clamp(currentAngle, minAngle, maxAngle);

            normalizedValue = Mathf.InverseLerp(minAngle, maxAngle, currentAngle);

            // EVENT OUTPUT (UI SLIDER STYLE)
            OnValueChanged?.Invoke(normalizedValue);
        }
        else
        {
            currentAngle = Mathf.Repeat(currentAngle, 360f);
        }

        ApplyRotation();
        previousHandLocal = handLocal;
    }

    void LateUpdate()
    {
        if (transform.parent != lockedParent)
            transform.SetParent(lockedParent, false);

        transform.localPosition = lockedLocalPosition;
        transform.localRotation = lockedLocalRotation;
        transform.localScale = lockedLocalScale;
    }

    void ApplyRotation()
    {
        rotatingMesh.localRotation =
            baseRotation * Quaternion.Euler(0f, currentAngle, 0f);
    }

    void SnapToStep()
    {
        if (snapAngles == null || snapAngles.Length == 0)
            return;

        float best = Mathf.Infinity;
        int index = 0;

        for (int i = 0; i < snapAngles.Length; i++)
        {
            float d = Mathf.Abs(Mathf.DeltaAngle(currentAngle, snapAngles[i]));

            if (d < best)
            {
                best = d;
                index = i;
            }
        }

        currentStep = index;
        currentAngle = snapAngles[index];

        ApplyRotation();

        OnStepChanged?.Invoke(index); // Use the int event instead
    }

    public void SetFromNormalized(float value, bool invokeEvent = false)
    {
        value = Mathf.Clamp01(value);

        currentAngle = Mathf.Lerp(minAngle, maxAngle, value);

        ApplyRotation();

        normalizedValue = value;

        if (invokeEvent)
            OnValueChanged?.Invoke(value);
    }
}