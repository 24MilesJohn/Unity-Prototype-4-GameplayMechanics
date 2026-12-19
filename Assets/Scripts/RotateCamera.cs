using UnityEngine;
using UnityEngine.InputSystem;

public class RotateCamera : MonoBehaviour
{
    public float rotateSpeed = 100f;
    private InputSystem_Actions controls;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    // Update is called once per frame
    void OnEnable()
    {
        controls.Player.Enable();
        Debug.Log(controls.Player.Move);
    }
    void Update()
    {
        float rotateInput = 0f;
        if (Keyboard.current == null) return;

        if (Keyboard.current.qKey.isPressed)
        {
            rotateInput -= 1f;
        }

        if (Keyboard.current.eKey.isPressed)
        {
            rotateInput += 1f;
        }

        transform.Rotate(Vector3.up,
            rotateInput * Time.deltaTime * rotateSpeed);
    }
}
