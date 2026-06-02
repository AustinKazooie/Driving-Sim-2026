using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

[RequireComponent(typeof(XRSimpleInteractable))]
public class VRButton : MonoBehaviour
{
    [Header("Visuals")]
    public Transform buttonCap;

    public Vector3 pressedLocalPosition;
    public Vector3 releasedLocalPosition;

    public float pressSpeed = 15f;

    [Header("Button")]
    public bool spamProtection = true;
    public float cooldown = 0.25f;

    [Header("Events")]
    public UnityEvent onPressed;

    bool isCoolingDown;
    bool isAnimating;

    XRSimpleInteractable interactable;
    GameManager gameManager;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();

        interactable.selectEntered.AddListener(OnPress);

        buttonCap.localPosition = releasedLocalPosition;

        gameManager = FindFirstObjectByType<GameManager>();
    }

    void OnDestroy()
    {
        interactable.selectEntered.RemoveListener(OnPress);
    }

    void OnPress(SelectEnterEventArgs args)
    {
        if (spamProtection && isCoolingDown)
            return;

        if (!isAnimating)
            StartCoroutine(PressAnimation());

        onPressed.Invoke();

        if (spamProtection)
            StartCoroutine(CooldownRoutine());
    }

    IEnumerator PressAnimation()
    {
        isAnimating = true;

        // PRESS IN
        while (Vector3.Distance(buttonCap.localPosition, pressedLocalPosition) > 0.001f)
        {
            buttonCap.localPosition = Vector3.Lerp(buttonCap.localPosition, pressedLocalPosition, Time.deltaTime * pressSpeed);
            yield return null;
        }

        buttonCap.localPosition = pressedLocalPosition;

        yield return new WaitForSeconds(0.05f);

        // RELEASE
        while (Vector3.Distance(buttonCap.localPosition, releasedLocalPosition) > 0.001f)
        {
            buttonCap.localPosition = Vector3.Lerp(buttonCap.localPosition, releasedLocalPosition, Time.deltaTime * pressSpeed);
            yield return null;
        }

        buttonCap.localPosition = releasedLocalPosition;

        isAnimating = false;
    }

    IEnumerator CooldownRoutine()
    {
        isCoolingDown = true;

        yield return new WaitForSeconds(cooldown);

        isCoolingDown = false;
    }
}