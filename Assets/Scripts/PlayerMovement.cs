using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 3.5f;

    private void Update()
    {
        float x = transform.position.x;
        float y = transform.position.y;

        if (Keyboard.current.wKey.isPressed) y += moveSpeed * Time.deltaTime;
        if (Keyboard.current.sKey.isPressed) y -= moveSpeed * Time.deltaTime;
        if (Keyboard.current.aKey.isPressed) x -= moveSpeed * Time.deltaTime;
        if (Keyboard.current.dKey.isPressed) x += moveSpeed * Time.deltaTime;

        transform.position = new Vector3(x, y, transform.position.z);
    }
}
