using UnityEngine;

[RequireComponent(typeof(Animator), typeof(SpriteRenderer), typeof(PlayerHealthPoint))]
public sealed class CatMotion : MonoBehaviour
{
    Animator anim;
    SpriteRenderer body;
    PlayerHealthPoint health;
    Vector3 last;
    float previousHP, still, busy;
    string state;
    bool held;

    void Awake()
    {
        anim = GetComponent<Animator>();
        health = GetComponent<PlayerHealthPoint>();
        body = GetComponent<SpriteRenderer>();
        previousHP = health.hp;
        last = transform.position;
    }

    void Play(string next)
    {
        if (state == next) return;
        state = next;
        anim.Play(next, 0, 0f);
    }

    void Update()
    {
        if (health.hp <= 0)
        {
            anim.updateMode = AnimatorUpdateMode.UnscaledTime;
            Play("Dead");
            return;
        }
        bool down = KeyManager.Held(KeyUI.KeyType.SpecialAction);
        bool attack = !held && (down || KeyManager.Pressed(KeyUI.KeyType.SpecialAction));
        held = down;
        if (Time.timeScale == 0) return;
        Vector3 delta = transform.position - last;
        last = transform.position;
        bool moving = delta.sqrMagnitude > 0.0000001f;
        if (Mathf.Abs(delta.x) > .0001f)
            body.flipX = (delta.x > 0) != (transform.lossyScale.x < 0);

        if (health.hp < previousHP)
        {
            previousHP = health.hp;
            Play("Hit");
            busy = .5f;
            still = 0;
            return;
        }
        if (busy > 0 && (busy -= Time.deltaTime) > 0) return;
        if (attack)
        {
            state = null;
            Play("Attack");
            busy = .5f;
            still = 0;
            return;
        }
        still = moving ? 0 : still + Time.deltaTime;
        if (still > 5.6f) still = 0;
        Play(moving ? "Walk" : still >= 4 ? "Sad" : "Idle");
    }
}

