
using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioClip musiqueNiveau1;
    public AudioClip musiqueNiveau2;
    public AudioClip musiqueNiveau3;

    public string[] scenesNiveau1;
    public string[] scenesNiveau2;
    public string[] scenesNiveau3;

    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;

        SceneManager.sceneLoaded += ChangerMusique;
    }

    void Start()
    {
        JouerMusique(SceneManager.GetActiveScene().name);
    }

    void ChangerMusique(Scene scene, LoadSceneMode mode)
    {
        JouerMusique(scene.name);
    }

    void JouerMusique(string nomScene)
    {
        AudioClip nouvelleMusique = null;

        if (System.Array.IndexOf(scenesNiveau1, nomScene) >= 0)
            nouvelleMusique = musiqueNiveau1;

        else if (System.Array.IndexOf(scenesNiveau2, nomScene) >= 0)
            nouvelleMusique = musiqueNiveau2;

        else if (System.Array.IndexOf(scenesNiveau3, nomScene) >= 0)
            nouvelleMusique = musiqueNiveau3;

        if (nouvelleMusique == null)
            return;

        if (audioSource.clip == nouvelleMusique &&
            audioSource.isPlaying)
            return;

        audioSource.clip = nouvelleMusique;
        audioSource.Play();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= ChangerMusique;
            Instance = null;
        }
    }
}
