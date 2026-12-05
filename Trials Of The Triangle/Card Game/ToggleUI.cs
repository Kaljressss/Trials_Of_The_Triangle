using UnityEngine;
using UnityEngine.InputSystem;

public class ToggleUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    [SerializeField] string inputName;
    [SerializeField] Canvas canvas;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (InputSystem.actions[inputName].WasPressedThisFrame())
        {
            canvas.gameObject.SetActive(!canvas.gameObject.activeInHierarchy);
        }
    }
}
