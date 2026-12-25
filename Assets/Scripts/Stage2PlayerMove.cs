using UnityEngine;
using UnityEngine.InputSystem;

public class Stage2PlayerMove : MonoBehaviour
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
        float clampedX = Mathf.Clamp(transform.position.x, -3.35f, 3.35f);
        float clampedY = Mathf.Clamp(transform.position.y, -2.39f, 4.5f);
        transform.position = new Vector2(clampedX, clampedY);
    }
}
