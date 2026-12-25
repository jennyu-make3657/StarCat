using UnityEngine;

public class Enemy3 : MonoBehaviour
{
    
    public float speed = 5f;       
    private Vector2 moveDirection = Vector2.zero;
    private bool isDirectionSet = false;

    public void SetDirection(Vector2 dir)
    {
        moveDirection = dir;
        if (TryGetComponent<Animator>(out var animator) && TryGetComponent<SpriteRenderer>(out var bird))
        {
            bool up = dir.y > 0 && Mathf.Abs(dir.y) >= Mathf.Abs(dir.x) * .5f;
            animator.Play(up ? "Up" : "Fly", 0, 0f);
            bird.flipX = !up && dir.x > 0f;
        }
        isDirectionSet = true;
    }

    void Update()
    {
        if (isDirectionSet)
        {
            transform.Translate(moveDirection * speed * Time.deltaTime);
        }
    }

    void OnBecameInvisible()
    {
        Destroy(gameObject);
    }
}


