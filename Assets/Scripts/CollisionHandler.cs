using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 2f;
    [SerializeField] AudioClip crashSFX;
    [SerializeField] AudioClip successSFX;
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] ParticleSystem successEffect;

    AudioSource audioSource;

    bool isControllable = true;
    bool isCollidible = true;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        RespondToDebugKeys();
    }
    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollidible = !isCollidible;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable || !isCollidible) { return; }

        switch (collision.gameObject.tag)
        {
            case "Friendly":
                ProcessFriendly();
                break;
            case "Fuel":
                ProcessFuel();
                break;
            case "Finish":
                FinishSequence();
                break;
            default:
                StartCrashSequence();
                break;
        }
    }

    private void FinishSequence()
    {
        // todo add VFX
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(successSFX);
        successEffect.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", levelLoadDelay);
    }

    private void StartCrashSequence()
    {
        // todo add VFX
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(crashSFX);
        crashEffect.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void ProcessFriendly()
    {
        Debug.Log("Friendly collision");
    }
    void ProcessFuel()
    {
        Debug.Log("Fuel collision");
    }
    void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextLevel = currentScene + 1;
        if (nextLevel == SceneManager.sceneCountInBuildSettings)
        {
            nextLevel = 0;
        }
        SceneManager.LoadScene(nextLevel);
    }
    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
