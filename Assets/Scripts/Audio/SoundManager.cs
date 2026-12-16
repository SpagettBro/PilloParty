using AudioSystem;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

	private void Awake()
	{
		if(instance == null)
			instance = this;
	}


	[Header("References")]
	public SoundLibrary library;
	public GameObject soundEmitter;


	public void PlaySound(string name)
	{
		SoundData data = library.GetLooseDataFromName(name);
		if (data == null)
			return;

		GameObject emitter = Instantiate(soundEmitter);
		AudioSource source = emitter.GetComponent<AudioSource>();

		InitializeSound(source, data);

		source.Play();
		Debug.Log("[SoundManager] Sound playing :: " + source.clip.name);
		StartCoroutine(WaitForSound(source));
	}

	public void PlaySound(string name, Vector3 position)
	{
		SoundData data = library.GetLooseDataFromName(name);
		if (data == null)
			return;

		GameObject emitter = Instantiate(soundEmitter);
		emitter.transform.position = position;
		AudioSource source = emitter.GetComponent<AudioSource>();

		InitializeSound(source, data);

		source.Play();
		StartCoroutine(WaitForSound(source));
	}

	public void PlayRandomSoundFromGroup(string groupName)
	{
		SoundData data = library.GetRandomDataFromGroup(groupName);
		if (data == null)
			return;

		GameObject emitter = Instantiate(soundEmitter);
		AudioSource source = emitter.GetComponent<AudioSource>();

		InitializeSound(source, data);

		source.Play();
		StartCoroutine(WaitForSound(source));
	}

	public void PlayRandomSoundFromGroup(string groupName, Vector3 position)
	{
		SoundData data = library.GetRandomDataFromGroup(groupName);
		if (data == null)
			return;

		GameObject emitter = Instantiate(soundEmitter);
		emitter.transform.position = position;
		AudioSource source = emitter.GetComponent<AudioSource>();

		InitializeSound(source, data);

		source.Play();
		StartCoroutine(WaitForSound(source));
	}

	private IEnumerator WaitForSound(AudioSource source)
	{
		Debug.Log("[SoundManager] coroutine started");
		yield return new WaitWhile(() => source.isPlaying);
		Debug.Log("[SoundManager] Sound finished playing :: " + source.clip.name);
		Destroy(source.gameObject);
	}

	private void InitializeSound(AudioSource source, SoundData data)
	{
		source.clip = data.clip;
		source.outputAudioMixerGroup = data.mixerGroup;
		source.loop = data.loop;
		source.playOnAwake = data.playOnAwake;
		
		source.pitch = data.pitch;
		source.spatialBlend = data.spatialBlend;

		source.dopplerLevel = data.dopplerLevel;
		source.spread = data.spread;
		source.rolloffMode = data.rolloffMode;
		source.minDistance = data.minDistance;
		source.maxDistance= data.maxDistance;
	}
}
