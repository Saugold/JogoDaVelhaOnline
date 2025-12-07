using UnityEngine;
using UnityEngine.UI;

public class UIVolumeSlider : MonoBehaviour
{
    public enum VolumeType { Music, SFX, Master }
    public VolumeType type;

    private Slider slider;

    private void Awake()
    {
        slider = GetComponent<Slider>();
    }

    private void Start()
    {
        float savedValue = 1f;

        switch (type)
        {
            case VolumeType.Music:
                savedValue = PlayerPrefs.GetFloat("MusicVolume", 1f);
                break;

            case VolumeType.SFX:
                savedValue = PlayerPrefs.GetFloat("SFXVolume", 1f);
                break;

            case VolumeType.Master:
                savedValue = PlayerPrefs.GetFloat("MasterVolume", 1f);
                break;
        }

        slider.value = savedValue;

    }

}
