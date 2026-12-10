using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class BatMovement : MonoBehaviour
{
    [SerializeField] KeyCode upKey = KeyCode.W;
    [SerializeField] KeyCode downKey = KeyCode.S;
    [SerializeField] Vector2 batSpeed;
    [SerializeField] float topBoundary;
    [SerializeField] float bottomBoundary;
    Rigidbody2D batBody;

    // part of the fix for using the new input system
    KeyControl up, down;

    // Start is called before the first frame update
    void Start()
    {
        batBody = GetComponent<Rigidbody2D>();

#if ENABLE_INPUT_SYSTEM
        // part of the fix for using the new input system
        up = InputControlPath.TryFindControl(Keyboard.current, "<Keyboard>/" + upKey.ToString()) as KeyControl;
        down = InputControlPath.TryFindControl(Keyboard.current, "<Keyboard>/" + downKey.ToString()) as KeyControl;
#endif
    }

    // Update is called once per frame
    void Update()
    {
#if ENABLE_INPUT_SYSTEM
        if (up.isPressed)
            batBody.AddForce(batSpeed);
        if (down.isPressed)
            batBody.AddForce(-batSpeed);
#elif ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKey(upKey))
            batBody.AddForce(batSpeed);
        if (Input.GetKey(downKey))
            batBody.AddForce(-batSpeed);
#endif

        if (transform.position.y > topBoundary)
            transform.position = new Vector3(transform.position.x, topBoundary);
        if (transform.position.y < bottomBoundary)
            transform.position = new Vector3(transform.position.x, bottomBoundary);
    }
}
