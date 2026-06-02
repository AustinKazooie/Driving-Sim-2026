using UnityEngine;

public class CarSFXManager : MonoBehaviour
{
    [Header("References")]
    public Rigidbody rb;
    public SimpleAutomaticCarController carController;

    [Header("Audio Sources")]
    public AudioSource engineSFXSource;
    public AudioSource collisionSFXSource;

    [Header("Engine SFX")]
    public float topSpeedMPH = 120f;
    public float minPitch = 0.8f;
    public float maxPitch = 2.0f;
    public float volumeBoost = 0.3f;
    public float engineSmoothing = 5f;

    [Header("Collision SFX")]
    public AudioClip collisionClip;

    [Header("Landing SFX")]
    public AudioClip landingClip;

    [Header("Ground Detection")]
    public LayerMask groundLayer;
    public float groundCheckDistance = 2f;
    public float airborneHeight = 1.5f;

    [Header("Randomization")]
    public Vector2 pitchRange = new Vector2(0.9f, 1.1f);
    public Vector2 volumeVariation = new Vector2(-0.2f, 0.2f);

    // Internal
    bool wasGrounded = true;
    bool becameAirborne = false;

    float engineBaseVolume;
    float collisionBaseVolume;

    void Start()
    {
        if (rb == null)
            rb = GetComponent<Rigidbody>();

        if (carController == null)
            carController = GetComponent<SimpleAutomaticCarController>();

        engineBaseVolume = engineSFXSource.volume;
        collisionBaseVolume = collisionSFXSource.volume;

        // Engine loop setup
        if (engineSFXSource != null)
        {
            engineSFXSource.loop = true;

            if (!engineSFXSource.isPlaying)
                engineSFXSource.Play();
        }
    }

    void Update()
    {
        UpdateEngineSFX();
        CheckLanding();
    }

    void UpdateEngineSFX()
    {
        if (carController == null || engineSFXSource == null)
            return;

        float speedMPH = carController.GetSpeedMPH();
        float normalizedSpeed = Mathf.Clamp01(speedMPH / topSpeedMPH);

        float targetPitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed);
        float targetVolume = engineBaseVolume + (normalizedSpeed * volumeBoost);

        engineSFXSource.pitch = Mathf.Lerp(engineSFXSource.pitch, targetPitch, Time.deltaTime * engineSmoothing);

        engineSFXSource.volume = Mathf.Lerp(engineSFXSource.volume, targetVolume, Time.deltaTime * engineSmoothing);
    }

    void CheckLanding()
    {
        bool grounded = Physics.Raycast(transform.position, Vector3.down, groundCheckDistance, groundLayer);

        // Became airborne
        if (!grounded && transform.position.y > airborneHeight)
        {
            becameAirborne = true;
        }

        // Landed
        if (becameAirborne && grounded && !wasGrounded)
        {
            PlayModulatedClip(landingClip, collisionSFXSource, collisionBaseVolume);
            becameAirborne = false;
        }

        wasGrounded = grounded;
    }

    void OnCollisionEnter(Collision collision)
    {
        PlayModulatedClip(collisionClip, collisionSFXSource, collisionBaseVolume);
    }

    void PlayModulatedClip(AudioClip clip, AudioSource source, float baseVolume)
    {
        if (clip == null || source == null)
            return;

        source.pitch = Random.Range(pitchRange.x, pitchRange.y);

        source.volume = Mathf.Clamp01(baseVolume + Random.Range(volumeVariation.x, volumeVariation.y));

        source.PlayOneShot(clip);

        source.volume = baseVolume;
    }
}