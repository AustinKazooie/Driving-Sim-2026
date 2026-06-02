using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ToggleInteractorComponents : MonoBehaviour
{
    [Header("Near Far")]
    public NearFarInteractor nearFarInteractor;
    public MonoBehaviour nearFarVisual; // Curve Visual Controller

    [Header("Teleport")]
    public XRRayInteractor teleportInteractor;

    public void EnableTeleportRay()
    {
        if (nearFarInteractor != null)
            nearFarInteractor.enabled = false;

        if (nearFarVisual != null)
            nearFarVisual.enabled = false;

        if (teleportInteractor != null)
            teleportInteractor.gameObject.SetActive(true);
    }

    public void DisableTeleportRay()
    {
        if (nearFarInteractor != null)
            nearFarInteractor.enabled = true;

        if (nearFarVisual != null)
            nearFarVisual.enabled = true;

        if (teleportInteractor != null)
            teleportInteractor.gameObject.SetActive(false);
    }
}