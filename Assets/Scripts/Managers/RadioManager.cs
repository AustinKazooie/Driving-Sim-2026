using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Events;

public class RadioManager : MonoBehaviour
{
    [Header("References")]
    public GameManager manager;

    [System.Serializable]
    public class RadioStation
    {
        public string name;
        public AudioClip[] songs;
        public AudioClip transitionClip;

        public AudioClip[] order;
        public AudioClip currentPlaying;
        public int queueIndex;

        public double broadcastTime;
        public double songStartTime;
    }

    [Header("Radio Stations")]
    public RadioStation[] stations;
    public int currentlyActiveStation;

    [Header("Knob")]
    public VRKnob volKnob;

    [Header("Data")]
    public float volumeVal;
    public int currentRadioStation;

    [Header("Audio Source")]
    public AudioSource mainSource;
    public AudioSource staticSource;

    public AudioMixer mainMixer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        manager = FindFirstObjectByType<GameManager>();
        SetVolumeOnLoad();
        for (int i = 0; i < stations.Length; i++)
        {
            ShuffleStations(stations[i]);
        }
    }

    void Update()
    {
        for (int i = 0; i < stations.Length; i++)
        {
            AdvanceStation(stations[i]);
        }

        SyncRadio();
    }

    void AdvanceStation(RadioStation station)
    {
        station.broadcastTime += Time.deltaTime;

        double songTime = station.broadcastTime - station.songStartTime;

        if (songTime >= station.currentPlaying.length)
        {
            station.queueIndex++;

            // reached end of playlist
            if (station.queueIndex >= station.order.Length)
            {
                ShuffleStations(station);
                return;
            }

            station.currentPlaying = station.order[station.queueIndex];
            station.songStartTime = station.broadcastTime;
        }
    }

    void ShuffleStations(RadioStation station)
    {
        station.order = station.songs.OrderBy(x => Random.value).ToArray();
        station.queueIndex = 0;
        station.currentPlaying = station.order[0];
        station.songStartTime = station.broadcastTime;
    }

    void SyncRadio()
    {
        RadioStation station = stations[currentlyActiveStation];

        if (mainSource.clip != station.currentPlaying)
        {
            mainSource.clip = station.currentPlaying;
            double songTime = station.broadcastTime - station.songStartTime;
            mainSource.time = Mathf.Clamp((float)songTime, 0, station.currentPlaying.length - 0.05f); 
            mainSource.Play();
        }
    }

    void SetVolumeOnLoad()
    {
        float savedVol = PlayerPrefs.GetFloat("musicVol", 1f); // default to 1 if not set

        savedVol = Mathf.Clamp(savedVol, 0.0001f, 1f);

        mainMixer.SetFloat("MusicVol", Mathf.Log10(savedVol) * 20f);

        volKnob.SetFromNormalized(savedVol, false); // Don't trigger event
        Debug.Log("Volume loaded: " + savedVol);
    }

    public void PlayTransition(int stationIndex)
    {
        if (stations == null || stations.Length == 0)
            return;

        stationIndex = Mathf.Clamp(stationIndex, 0, stations.Length - 1);

        StopAllCoroutines();
        StartCoroutine(TransitionRoutine(stationIndex));
    }

    private IEnumerator TransitionRoutine(int stationIndex)
    {
        RadioStation station = stations[stationIndex];

        // 1. Play transition sound
        if (station.transitionClip != null)
        {
            mainSource.Stop();
            mainSource.clip = station.transitionClip;
            mainSource.loop = false;
            mainSource.Play();

            yield return new WaitForSeconds(station.transitionClip.length);
        }

        // 2. Move to station
        currentlyActiveStation = stationIndex;
    }

    //Public methods
    public void SetMusicVolume(float vol)
    {
        vol = Mathf.Clamp(vol, 0.0001f, 1f);

        manager.musicVol = vol;

        mainMixer.SetFloat("MusicVol", Mathf.Log10(vol) * 20f);

        PlayerPrefs.SetFloat("musicVol", vol);
        PlayerPrefs.Save();
    }

    public void SetStation(int index)  
    {
        if (index == currentlyActiveStation) return;

        index = Mathf.Clamp(index, 0, stations.Length - 1);

        currentlyActiveStation = index;

        PlayTransition(index);
    }
}
