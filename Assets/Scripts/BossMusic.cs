using UnityEngine;
using System.Collections;

public class BossMusic : MonoBehaviour
{

    public BackgroundAudioPlayer backgroundAudioPlayer;

    public AudioClip boss_clip;

    private AudioSource player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            backgroundAudioPlayer.FadeOut();
            FadeInBossMusic();
        }
    }

    void FadeInBossMusic()
    {
        StartCoroutine(FadeInBossMusicAsync());
    }

    IEnumerator FadeInBossMusicAsync()
    {
        yield return new WaitForSeconds(1.0f);
        player.clip = boss_clip;
        player.loop = true;
        player.Play();
        for (int i = 0; i <= 20; i++)
        {
            player.volume = i * 0.05f;
            yield return new WaitForSeconds(0.05f);
        }
    }

}
