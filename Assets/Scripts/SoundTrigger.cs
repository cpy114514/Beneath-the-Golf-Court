using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(AudioSource))]
public class TriggerSound : MonoBehaviour
{
    public string targetTag = "Ball";  // ÷ªœÏ”¶«Ú

    [Header("Play Mode")]
    public bool playOnEnter = true;
    public bool stopOnExit = false;

    [Header("Loop Settings")]
    public bool loop = false;

    [Header("Trigger Settings")]
    public bool playOnlyOnce = false;

    AudioSource audioSource;
    bool hasPlayed = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.loop = loop;
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag))
            return;

        if (playOnlyOnce && hasPlayed)
            return;

        if (playOnEnter)
        {
            audioSource.PlayOneShot(audioSource.clip);
            hasPlayed = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag(targetTag))
            return;

        if (stopOnExit && loop)
        {
            audioSource.Stop();
        }
    }
}