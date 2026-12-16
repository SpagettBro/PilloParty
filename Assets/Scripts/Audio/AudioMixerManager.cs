using UnityEngine;
using UnityEngine.Audio;

public class AudioMixerManager : MonoBehaviour
{
    public static AudioMixerManager instance;

	private void Awake()
	{
		if (instance == null)
			instance = this;
	}

	[Header("References")]
    [SerializeField] private AudioMixer mixer;


	public void SetSFXVolume(float volume)
	{
		mixer.SetFloat("sfxVolume", Mathf.Log10(volume) * 20f);
	}

	public void SetMusicVolume(float volume)
	{
		mixer.SetFloat("musicVolume", Mathf.Log10(volume) * 20f);
	}

	public void SetMasterVolume(float volume)
	{
		mixer.SetFloat("masterVolume", Mathf.Log10(volume) * 20f);
	}
}
