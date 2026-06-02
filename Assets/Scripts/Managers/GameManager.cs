using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR.Interaction.Toolkit.Locomotion.Comfort;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public static GameManager instance;
    public FadeCanvas fadeCanvas;
    public TitleScreenManager titleScreenManager;
    public TimeManager timeManager;
    public GameObject tutorial;

    [Header("Data")]
    public float musicVol;
    public float sfxVol;
    public int score;

    [Header("Scene")]
    public CurrentScene scene;

    [Header("Vinette")]
    public bool useVinette;
    public GameObject vignette;

    public enum CurrentScene
    {
        TitleScreen,
        ArduinoTestingScene,
        MainDrivingScene,
        RacingScene
    }

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Listen for scene changes
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    //Public Methods
    public void LoadSceneWithFade(string sceneName, float time = 0)
    {
        StartCoroutine(LoadSceneCoroutine(sceneName, time));
    }

    //Private Methods
    void OnSceneLoaded(Scene loadedScene, LoadSceneMode mode)
    {
        SetupScene(loadedScene);
    }

    void SetupScene(Scene loadedScene)
    {
        fadeCanvas = FindFirstObjectByType<FadeCanvas>();

        if (fadeCanvas != null)
        {
            fadeCanvas.QuickFadeOut();
        }

        switch (loadedScene.name)
        {
            case "TitleScreen":
                scene = CurrentScene.TitleScreen;

                titleScreenManager = FindFirstObjectByType<TitleScreenManager>();
                break;

            case "ArduinoTestingScene":
                scene = CurrentScene.ArduinoTestingScene;
                break;

            case "MainDrivingScene":
                scene = CurrentScene.MainDrivingScene;

                timeManager = FindFirstObjectByType<TimeManager>();

                vignette = GameObject.Find("VignetteCanvas");
                if (vignette != null)
                {
                    vignette.SetActive(useVinette);
                }
                break;
            case "RacingScene":
                scene = CurrentScene.RacingScene;

                timeManager = FindFirstObjectByType<TimeManager>();

                vignette = GameObject.Find("VignetteCanvas");
                if (vignette != null)
                {
                    vignette.SetActive(useVinette);
                }
                break;
        }
    }

    IEnumerator LoadSceneCoroutine(string sceneName, float time = 0)
    {
        // Make sure fadeCanvas exists
        fadeCanvas = FindFirstObjectByType<FadeCanvas>();

        if (fadeCanvas != null)
        {
            fadeCanvas.QuickFadeIn();
            if(time == 0)
            {
                yield return new WaitForSeconds(fadeCanvas.quickFadeDuration);
            }
            else
            {
                yield return new WaitForSeconds(time);
            }
        }

        SceneManager.LoadScene(sceneName);
    }
}