using UnityEngine;
using UnityEngine.Audio;

/// <summary> 
/// Manages audio 
/// </summary>

/// <remarks>
/// Maintained by: Xiangyu Luo
/// </remarks>
public class AudioManager : MonoBehaviour 
{
    public static AudioManager instance;

    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private AudioSource sfxObject;
    [SerializeField] private AudioSource musicSource;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(this.gameObject);

        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
        }
    }

    /// <summary> 
    /// plays a oneshot audio clip, set persistent = true if audio needs to persist between scene changes
    /// pitchVariance is multiplicative
    /// </summary>
    public void PlaySFXClip(AudioClip audioClip, Transform spawnTransform, float volume, bool isPersistent = false, float pitch = 1f, float pitchVariance = 0f)
    {
        AudioSource audioSource = Instantiate(sfxObject, spawnTransform.position, Quaternion.identity);
        if (isPersistent)
        {
            DontDestroyOnLoad(audioSource.gameObject);
        }

        float varianceMultiplier = Random.Range(1f - pitchVariance, 1f + pitchVariance);
        float finalPitch = Mathf.Max(0.01f, pitch * varianceMultiplier);

        audioSource.clip = audioClip;
        audioSource.volume = volume;
        audioSource.pitch = finalPitch;
        audioSource.Play();

        float clipLength = audioSource.clip.length / finalPitch;
        Destroy(audioSource.gameObject, clipLength);
    }

    /// <summary> 
    /// plays a random oneshot audio clip from a pool of clips, set persistent = true if audio needs to persist between scene changes
    /// pitchVariance is multiplicative
    /// </summary>
    public void PlayRandomSFXClip(AudioClip[] audioClips, Transform spawnTransform, float volume, bool isPersistent = false, float pitch = 1f, float pitchVariance = 0f)
    {
        int rand = Random.Range(0, audioClips.Length);
        PlaySFXClip(audioClips[rand], spawnTransform, volume, isPersistent, pitch, pitchVariance);
    }

    /// <summary>
    /// plays a looping music clip
    /// if same clip already playing, will not restart, unless restartIfSame is true
    /// </summary>
    public void PlayMusic(AudioClip musicClip, float volume = 1f, bool restartIfSame = false, float speed = 1f)
    {
        float finalSpeed = Mathf.Max(0.01f, speed);

        if (!restartIfSame && musicSource.clip == musicClip && musicSource.isPlaying)
        {
            musicSource.volume = volume;
            musicSource.pitch = finalSpeed;
            return;
        }


        musicSource.clip = musicClip;
        musicSource.volume = volume;
        musicSource.pitch = finalSpeed;
        musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }


    public static float LinearToDecibels(float linear, float minDb = -80f)
    {
        if (linear <= 0.0001f)
            return minDb;

        return Mathf.Clamp(Mathf.Log10(linear) * 20f, minDb, 0f);
    }


    public void SetMasterVolume(float volume)
    {
        //audioMixer.SetFloat("MasterVolume", volume);
        audioMixer.SetFloat("MasterVolume", LinearToDecibels(volume));
    }
    public void SetSFXVolume(float volume)
    {
        //audioMixer.SetFloat("SFXVolume", volume);
        audioMixer.SetFloat("SFXVolume", LinearToDecibels(volume));
    }
    public void SetMusicVolume(float volume)
    {
        //audioMixer.SetFloat("MusicVolume", volume);
        audioMixer.SetFloat("MusicVolume", LinearToDecibels(volume));
    }
}
