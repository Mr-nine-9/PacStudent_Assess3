using UnityEngine;

public class BackgroundMusicController : MonoBehaviour
{
    public AudioSource musicSource;
    public AudioClip normalMusic;
    private float switchTime;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        switchTime = Mathf.Min(musicSource.clip.length, 3f);
    }

    // Update is called once per frame
    void Update()
    {
        switchTime -= Time.deltaTime;

        if (switchTime <= 0f)
        {
            musicSource.Stop();
            musicSource.clip = normalMusic;
            musicSource.loop = true;
            musicSource.Play();

            enabled = false;
        }
    }
}
