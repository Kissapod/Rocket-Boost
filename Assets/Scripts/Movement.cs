using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        thrust.Enable();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (thrust.IsPressed())
        {
            Debug.Log("Pressed");
        }
    }
}
