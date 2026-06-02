using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class DriveLever : MonoBehaviour
{
    [Header("References")]
    public Transform leverRoot;
    public SimpleAutomaticCarController controller;

    XRGrabInteractable grab;
    IXRSelectInteractor interactor;

    [Header("Lever")]
    public float minZ = -0.05f;
    public float maxZ = 0.05f;

    [Header("State")]
    public int gearState;

    Vector3 grabHandLocal;
    float grabLeverZ;
    float lockedZ;
    bool pendingGrab;
    Quaternion lockedRotation;

    float currentZ; // add as class field — tracks lever Z independently of transform

    void Awake()
    {
        lockedRotation = transform.localRotation;

        grab = GetComponent<XRGrabInteractable>();
        grab.trackPosition = false;
        grab.trackRotation = false;
        grab.throwOnDetach = false;

        grab.selectEntered.AddListener(OnGrab);
        grab.selectExited.AddListener(OnRelease);
    }

    void OnDestroy()
    {
        grab.selectEntered.RemoveListener(OnGrab);
        grab.selectExited.RemoveListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        interactor = args.interactorObject;
        pendingGrab = true; // handle reparent next frame after XR is done
    }

    void OnRelease(SelectExitEventArgs args)
    {
        interactor = null;
        pendingGrab = false;

        transform.SetParent(leverRoot);
        transform.localRotation = lockedRotation;

        // Use tracked Z, not transform which may be corrupted by car movement
        float reverseDist = Mathf.Abs(currentZ - minZ);
        float neutralDist = Mathf.Abs(currentZ - 0f);
        float driveDist = Mathf.Abs(currentZ - maxZ);

        float minDist = Mathf.Min(reverseDist, neutralDist, driveDist);

        if (minDist == reverseDist)
        { lockedZ = minZ; gearState = -1; controller.drivingState = SimpleAutomaticCarController.DrivingState.Reverse; }
        else if (minDist == driveDist)
        { lockedZ = maxZ; gearState = 1; controller.drivingState = SimpleAutomaticCarController.DrivingState.Drive; }
        else
        { lockedZ = 0f; gearState = 0; controller.drivingState = SimpleAutomaticCarController.DrivingState.Neutral; }

        transform.localPosition = new Vector3(0f, 0f, lockedZ);
    }

    void Update()
    {
        // Always enforce rotation
        transform.localRotation = lockedRotation;

        if (interactor == null)
        {
            transform.SetParent(leverRoot);
            transform.localPosition = new Vector3(0f, 0f, lockedZ);
            return;
        }

        // First frame after grab — XR has finished unparenting, now we take control
        if (pendingGrab)
        {
            transform.SetParent(leverRoot);
            transform.localPosition = new Vector3(0f, 0f, lockedZ);
            transform.localRotation = lockedRotation;

            Transform ct = ((MonoBehaviour)interactor).transform;
            grabHandLocal = leverRoot.InverseTransformPoint(ct.position);
            grabLeverZ = lockedZ;
            pendingGrab = false;
            return;
        }

        Transform controllerTransform = ((MonoBehaviour)interactor).transform;
        Vector3 currentHandLocal = leverRoot.InverseTransformPoint(controllerTransform.position);

        float deltaZ = currentHandLocal.z - grabHandLocal.z;
        float z = Mathf.Clamp(grabLeverZ + deltaZ, minZ, maxZ);

        Vector3 localPos = transform.localPosition;
        localPos.z = z;
        transform.localPosition = localPos;

        grabHandLocal = currentHandLocal;
        grabLeverZ = z;
        currentZ = z; // keep currentZ in sync
    }
}