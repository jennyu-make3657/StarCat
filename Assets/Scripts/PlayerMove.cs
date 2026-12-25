using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove: MonoBehaviour
{
    public float moveSpeed = 5f;
    private InputAction move;
    void OnEnable()
    {
        move = InputSystem.actions.FindAction("Player/Move", true);
        move.Enable();
    }

    void Update()
    {
        Vector2 moveInput = move.ReadValue<Vector2>().normalized;

        transform.Translate(moveInput * moveSpeed * Time.deltaTime);

        // 화면 밖 제한
        float clampedX = Mathf.Clamp(transform.position.x, -8.5f, 8.5f);
        float clampedY = Mathf.Clamp(transform.position.y, -4.5f, 4.5f);
        transform.position = new Vector2(clampedX, clampedY);
    }
}
