using System.Collections;
using TMPro;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class TitleScreenManager : MonoBehaviour
{
    [Header("Script References")]
    public GameManager gameManager;

    [Header("Title Screen to Options Animation")]
    public RectTransform mainScreen;
    public RectTransform optionsScreen;
    public CanvasGroup mainMenuGroup;
    public CanvasGroup optionsMenuGroup;
    public float speed;

    [Header("High Score")]
    public TextMeshProUGUI scoreText;

    [Header("Sliders")]
    public Slider musicSlider;
    public Slider sfxSlider;
    public Toggle vignetteToggle;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip sfxConfirmationClip;

    [Header("Mixer")]
    [SerializeField] AudioMixer mainMixer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        if (PlayerPrefs.HasKey("musicVol"))
        {
            LoadVolume();
        }
        else
        {
            SetMusicVolume();
            SetSFXVolume();
        }

        if (PlayerPrefs.HasKey("score"))
        {
            scoreText.text = $"High Score: {PlayerPrefs.GetFloat("score")}";
        }
        else
        { 
            scoreText.text = $"High Score: 0";
        }
        if (PlayerPrefs.HasKey("time"))
        {
            scoreText.text += $"\nBest Time:\n{PlayerPrefs.GetString("time")}";
        }
        else
        {
            scoreText.text += $"\nBest Time:\n00.00.000";
        }

        if (PlayerPrefs.HasKey("usingVignette"))
        {
            if (PlayerPrefs.GetInt("usingVignette") == 1)
            {
                vignetteToggle.isOn = true;
            }
        }
    }

    //Public Methods
    public void SetMusicVolume()
    {
        gameManager.musicVol = musicSlider.value;
        mainMixer.SetFloat("MusicVol", Mathf.Log10(gameManager.musicVol) * 20);
        PlayerPrefs.SetFloat("musicVol", gameManager.musicVol);

        PlayerPrefs.Save();
    }

    public void SetSFXVolume()
    {
        gameManager.sfxVol = sfxSlider.value;
        mainMixer.SetFloat("SFXVol", Mathf.Log10(gameManager.sfxVol) * 20);
        PlayerPrefs.SetFloat("sfxVol", gameManager.sfxVol);

        PlayerPrefs.Save();
    }

    public void StartButtonPressed(string sceneName)
    {
        GameManager.instance.LoadSceneWithFade(sceneName);
    }

    public void EnableVinette(bool enable)
    {
        GameManager.instance.useVinette = enable;
        if(enable) { PlayerPrefs.SetInt("usingVignette", 1);}
        else { PlayerPrefs.SetInt("usingVignette", 0); }
        PlayerPrefs.Save();
    }

    public void ChangeMenus(bool goingToOptions)
    {
        StartCoroutine(MoveOptionsToFront(goingToOptions));
    }

    //Internal Methods
    void LoadVolume()
    {
        musicSlider.value = PlayerPrefs.GetFloat("musicVol");
        sfxSlider.value = PlayerPrefs.GetFloat("sfxVol");

        SetMusicVolume();
        SetSFXVolume();
    }

    public void ResetPlayerPrefs()
    {
        PlayerPrefs.SetString("time", "00.00.000");
        PlayerPrefs.SetString("score", "0");
    }

    public IEnumerator MoveOptionsToFront(bool goingToOptions)
    {
        if (goingToOptions)
        {
            mainMenuGroup.interactable = false;
            mainMenuGroup.blocksRaycasts = false;

            optionsMenuGroup.interactable = true;
            optionsMenuGroup.blocksRaycasts = true;
        }
        else
        {
            mainMenuGroup.interactable = true;
            mainMenuGroup.blocksRaycasts = true;

            optionsMenuGroup.interactable = false;
            optionsMenuGroup.blocksRaycasts = false;
        }

        Vector3 mainStart = mainScreen.position;
        Vector3 optionsStart = optionsScreen.position;

        float targetX = optionsStart.x;

        while (Mathf.Abs(mainScreen.position.x - targetX) > 0.01f || Mathf.Abs(optionsScreen.position.x - mainStart.x) > 0.01f)
        {
            Vector3 mainPos = mainScreen.position;
            mainPos.x = Mathf.MoveTowards(mainPos.x, targetX, speed * Time.deltaTime);
            mainScreen.position = mainPos;

            Vector3 optionsPos = optionsScreen.position;
            optionsPos.x = Mathf.MoveTowards(optionsPos.x, mainStart.x, speed * Time.deltaTime);
            optionsScreen.position = optionsPos;

            yield return null;
        }

        // Snap exactly to final positions
        Vector3 finalMain = mainScreen.position;
        finalMain.x = targetX;
        mainScreen.position = finalMain;

        Vector3 finalOptions = optionsScreen.position;
        finalOptions.x = mainStart.x;
        optionsScreen.position = finalOptions;
    }
}


