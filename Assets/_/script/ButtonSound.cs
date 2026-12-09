
using UnityEngine;
using UnityEngine.UI;

public class ButtonSound : MonoBehaviour
{
    public AudioClip sonClic;

    private AudioSource audioSource;

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        GetComponent<Button>().onClick.AddListener(JouerSon);
    }

    void JouerSon()
    {
        audioSource.PlayOneShot(sonClic);
    }
}
