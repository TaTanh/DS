using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance { get; private set; }
    private AudioSource soundSource;
    private AudioSource musicSource;

    private void Awake()
    {
        //Keep this object even when we go to new scene
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            soundSource = GetComponent<AudioSource>();
            musicSource = transform.GetChild(0).GetComponent<AudioSource>();

            //Assign initial volumes
            ChangeMusicVolume(0);
            ChangeSoundVolume(0);

            // Start music from this scene's clip (singleton first load)
            if (musicSource != null && musicSource.clip != null)
            {
                musicSource.loop = true;
                musicSource.Play();
            }
        }
        //Destroy duplicate gameobjects — pass scene BGM to singleton before destroying
        else if (instance != this)
        {
            AudioSource newMusicSource = transform.GetChild(0).GetComponent<AudioSource>();
            if (newMusicSource != null && newMusicSource.clip != null)
            {
                // Only switch/restart if the clip is different
                instance.PlayMusic(newMusicSource.clip);
            }
            Destroy(gameObject);
            return;
        }
    }
    public void PlayMusic(AudioClip _clip, bool loop = true)
    {
        if (musicSource == null) return;
        if (musicSource.clip == _clip && musicSource.isPlaying) return;

        musicSource.clip = _clip;
        musicSource.loop = loop;
        musicSource.Play();
    }
    public void StopMusic()
    {
        if (musicSource == null) return;
        musicSource.Stop();
        musicSource.clip = null;
    }
    public void PlaySound(AudioClip _sound)
    {
        if (_sound == null) return;
        soundSource.PlayOneShot(_sound);
    }

    public void ChangeSoundVolume(float _change)
    {
        ChangeSourceVolume(1, "soundVolume", _change, soundSource);
    }
    public void ChangeMusicVolume(float _change)
    {
        ChangeSourceVolume(0.3f, "musicVolume", _change, musicSource);
    }

    private void ChangeSourceVolume(float baseVolume, string volumeName, float change, AudioSource source)
    {
        //Get initial value of volume and change it
        float currentVolume = PlayerPrefs.GetFloat(volumeName, 1);
        currentVolume += change;

        //Check if we reached the maximum or minimum value
        if (currentVolume > 1)
            currentVolume = 0;
        else if (currentVolume < 0)
            currentVolume = 1;

        //Assign final value
        float finalVolume = currentVolume * baseVolume;
        source.volume = finalVolume;

        //Save final value to player prefs
        PlayerPrefs.SetFloat(volumeName, currentVolume);
    }
}