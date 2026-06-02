using UnityEngine;

/// <summary>
/// Toggles particle system
/// </summary>
[RequireComponent(typeof(ParticleSystem))]
public class ToggleParticle : MonoBehaviour
{
    private ParticleSystem currentParticleSystem = null;
    public bool isOn = false;

    private void Awake()
    {
        currentParticleSystem = GetComponent<ParticleSystem>();
        if (isOn)
        {
            currentParticleSystem.Play();
        }
        else if (!isOn)
        {
            currentParticleSystem.Stop();
        }
    }

    public void Play()
    {
        currentParticleSystem.Play();
        isOn = true;
    }

    public void Stop()
    {
        currentParticleSystem.Stop();
        isOn = false;
    }

    private void OnValidate()
    {
        if(currentParticleSystem)
        {
            ParticleSystem.MainModule main = currentParticleSystem.main;
            main.playOnAwake = false;
        }
    }
}
