using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{

    [SerializeField] AudioMixer mixer;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;
    [SerializeField] Slider masterSlider;

    void Start()
    {
        musicSlider.value = PlayerPrefs.GetFloat("MusicVol", 0.5f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVol", 0.5f);
        masterSlider.value = PlayerPrefs.GetFloat("MasterVol", 0.5f);
        SetMaster(masterSlider.value);
        SetMusic(musicSlider.value);
        SetSFX(sfxSlider.value);
    }

    public void SetMusic(float v) => Apply("MusicVol", v);
    public void SetSFX(float v) => Apply("SFXVol", v);
    public void SetMaster(float v) => Apply("MasterVol", v);

    // purely just to make slider volume feel linear to ears.
    void Apply(string param, float v)
    {
        mixer.SetFloat(param, Mathf.Log10(Mathf.Max(v, 0.0001f)) * 20f);
        PlayerPrefs.SetFloat(param, v);
    }

    void Update()
    {
        
    }
}
