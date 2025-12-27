using UnityEngine;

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
                ProcessDamage();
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
    void ProcessDamage()
    {
        Debug.Log("Take Damage");
    }
}
