using UnityEngine;
using System;
using System.Collections;
using UnityEngine.UI;

public class TimeManager : MonoBehaviour
{
    [Header("References")]
    public GameManager gameManager;
    public RacingManager racingManager;
    
    [Header("Bumper Car Scene")]
    public GameObject clock;
    public Transform clockHand;
    public AudioClip halfwayBell;
    public AudioClip finalBell;
    public float bumperCarsRoundTimeSeconds = 120f;

    [Header("Racing Scene")]
    public Sprite[] blinkingLights;
    public RawImage _light;
    public float delayTimeForLight;
    public AudioClip racingBeeps;
    public TMPro.TextMeshProUGUI timerText;
    public int lapsToWin = 3;

    private string formattedTime;

    [Header("Global SFX")]
    public AudioSource source;
    public GameObject tutorial;
    public bool roundActive;

    private float currentTime;
    private bool halfwayBool;

    public Action mainMethod;

    public void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
    }

    public void InitializeBumperCars()
    {
        currentTime = 0f;

        // Reset hand rotation
        clockHand.localRotation = Quaternion.Euler(0, 0, 0);

        mainMethod = BumperCarsTimeMethod;

        roundActive = true;
    }

    public void InitializeRacing()
    {
        currentTime = 0f;

        StartCoroutine(RacingLights());

        mainMethod = ManageStopWatch;
    }

    void Update()
    {
        if (!roundActive)
            return;

        currentTime += Time.deltaTime;

        mainMethod?.Invoke();
    }

    void BumperCarsTimeMethod()
    {
        float normalizedTime = currentTime / bumperCarsRoundTimeSeconds;

        // Rotate counterclockwise smoothly
        float rotationZ = 720f * normalizedTime;

        clockHand.localRotation = Quaternion.Euler(0, 0, rotationZ);

        if (normalizedTime > .5 && !halfwayBool)
        {
            source.PlayOneShot(halfwayBell);
            halfwayBool = true;
        }

        if (currentTime >= bumperCarsRoundTimeSeconds && roundActive)
        {
            roundActive = false;

            EndRound();
        }
    }

    void ManageStopWatch()
    {
        TimeSpan timeSpan = TimeSpan.FromSeconds(currentTime);

        formattedTime = string.Format("{0:00}:{1:00}:{2:000}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);

        timerText.text = $"Current Time:\n{formattedTime}\nLaps Completed: {racingManager.laps}";
    }

    IEnumerator RacingLights()
    {
        yield return null;

        source.PlayOneShot(racingBeeps);

        yield return new WaitForSeconds(delayTimeForLight);

        for (int i = 0; i < blinkingLights.Length; i++)
        {
            _light.texture = blinkingLights[i].texture;
            yield return new WaitForSeconds(delayTimeForLight);
        }

        roundActive = true;
    }

    public void FinishRace()
    {
        roundActive = false;

        float bestTime = PlayerPrefs.GetFloat("bestTime", Mathf.Infinity);

        if (currentTime < bestTime)
        {
            PlayerPrefs.SetFloat("bestTime", currentTime);
            PlayerPrefs.SetString("time", formattedTime);

            Debug.Log("New Best Time!");
        }

        PlayerPrefs.Save();

        EndRound();
    }

    void EndRound()
    {
        Debug.Log("Round Over");

        source.PlayOneShot(finalBell);
        gameManager.LoadSceneWithFade("TitleScreen", 2);
    }

    public void CloseTutorial()
    {
        if (gameManager.scene == GameManager.CurrentScene.RacingScene)
        {
            InitializeRacing();
        }
        else if (gameManager.scene == GameManager.CurrentScene.MainDrivingScene)
        {
            InitializeBumperCars();
        }

        tutorial.SetActive(false);
    }
}