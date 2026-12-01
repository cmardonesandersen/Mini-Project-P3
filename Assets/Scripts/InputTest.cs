using UnityEngine;
using UnityEngine.InputSystem;
public class InputTest : MonoBehaviour
{
    void Update()
    {
        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
            Debug.Log("POINTER press at " + Pointer.current.position.ReadValue() + " (" + Pointer.current.GetType().Name + ")");

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            Debug.Log("TOUCH press");

#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetMouseButtonDown(0))
            Debug.Log("LEGACY click at " + Input.mousePosition);
#endif
    }
}