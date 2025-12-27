using UnityEngine;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        switch (collision.gameObject.tag)
        {
            case "Friendly":
                ProcessFriendly();
                break;
            case "Fuel":
                ProcessFuel();
                break;
            case "Finish":
                ProcessFinish();
                break;
            default:
                ReloadLevel();
                break;
        }
    }

    void ProcessFriendly()
    {
        Debug.Log("Friendly collision");
    }
    void ProcessFuel()
    {
        Debug.Log("Fuel collision");
    }
    void ProcessFinish()
    {
        Debug.Log("Finish collision");
    }
    void ReloadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
