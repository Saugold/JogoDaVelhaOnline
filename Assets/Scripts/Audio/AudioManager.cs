using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Mixer")]
    [SerializeField] private AudioMixer mixer;

    [Header("Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource masterSource;

    [Header("Sounds")]
    [SerializeField] private AudioClip backgroundMusic;
    [SerializeField] private AudioClip buttonSound;

    private const string MUSIC_KEY = "MusicVolume";
    private const string SFX_KEY = "SFXVolume";
    private const string MASTER_KEY = "MasterVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        PlayMusic(true);
    }


    public void PlayMusic(bool loop = true)
    {
        if (backgroundMusic == null) return;
        musicSource.clip = backgroundMusic;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayVFX(AudioClip clip)
    {
        if (clip == null) return;
        masterSource.PlayOneShot(clip);
    }

    public void ClickButton()
    {
        PlaySFX(buttonSound);
    }



    public void SetMusicVolume(Slider slider)
    {
        SetMusicVolume(slider.value);
        PlayerPrefs.SetFloat(MUSIC_KEY, slider.value);
    }

    public void SetSFXVolume(Slider slider)
    {
        SetSFXVolume(slider.value);
        PlayerPrefs.SetFloat(SFX_KEY, slider.value);
    }

    public void SetMasterVolume(Slider slider)
    {
        SetMasterVolume(slider.value);
        PlayerPrefs.SetFloat(MASTER_KEY, slider.value);
    }


    private void SetMusicVolume(float value)
    {
        mixer.SetFloat("MusicVolume", VolumeToDB(value));
    }

    private void SetSFXVolume(float value)
    {
        mixer.SetFloat("SFXVolume", VolumeToDB(value));
    }

    private void SetMasterVolume(float value)
    {
        mixer.SetFloat("MasterVolume", VolumeToDB(value));
    }


    private float VolumeToDB(float value)
    {
        if (value <= 0.0001f)
            return -80f; // mudo
        return Mathf.Log10(value) * 20;
    }


    private void LoadVolumes()
    {
        float music = PlayerPrefs.GetFloat(MUSIC_KEY, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);

        SetMusicVolume(music);
        SetSFXVolume(sfx);
        SetMasterVolume(master);
    }
}
