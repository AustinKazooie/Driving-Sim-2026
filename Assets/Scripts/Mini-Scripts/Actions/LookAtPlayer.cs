using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/// <summary>
/// Make the object look at the XR Origin's camera
/// </summary>
public class LookAtPlayer : MonoBehaviour
{
    [Header("Direction")]
    [Tooltip("Follow x axis")]
    public bool lookX = false;

    [Tooltip("Follow y axis")]
    public bool lookY = false;

    [Tooltip("Follow z axis")]
    public bool lookZ = false;

    [Header("Invert")]
    [Tooltip("Invert all values")]
    public bool invert;

    [Header("Cam")]
    [SerializeField] string camTag;
    [SerializeField] GameObject cameraObject = null;
    private Vector3 originalRotation = Vector3.zero;

    private void Start()
    {
        if (cameraObject == null)
            cameraObject = GameObject.FindWithTag(camTag);

        // Use the prefab/inspector rotation, not the runtime transform
        originalRotation = new Vector3(
            lookX ? 0 : transform.eulerAngles.x,
            lookY ? 0 : transform.eulerAngles.y,
            lookZ ? 0 : transform.eulerAngles.z
        );
    }

    private void Update()
    {
        LookAt();
    }

    private void LookAt()
    {
        Vector3 direction = invert
            ? transform.position - cameraObject.transform.position
            : cameraObject.transform.position - transform.position;

        if (direction.sqrMagnitude < 0.001f) return;

        Vector3 newRotation = Quaternion.LookRotation(direction, Vector3.up).eulerAngles;

        transform.rotation = Quaternion.Euler(
            lookX ? newRotation.x : originalRotation.x,
            lookY ? newRotation.y : originalRotation.y,
            lookZ ? newRotation.z : originalRotation.z
        );
    }
}
