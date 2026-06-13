using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource audioSource;

    public AudioClip flapSound;
    public AudioClip scoreSound;
    public AudioClip hitSound;
    public AudioClip swooshSound;
    public AudioClip dieSound;


    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioClip bgMusic;


    public static AudioManager instance=null;
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
       
    }
    void Start()
    {
        musicSource.clip = bgMusic;
        musicSource.Play();
    }
    public void PlayFlap()
    {
        audioSource.PlayOneShot(flapSound);
    }

    public void PlayScore()
    {
        audioSource.PlayOneShot(scoreSound);
    }

    public void PlayHit()
    {
        audioSource.PlayOneShot(hitSound);
    }

    public void PlayDie()
    {
        audioSource.PlayOneShot(dieSound);
    }
}