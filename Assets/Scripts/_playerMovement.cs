using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class _playerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator _animation;

    private float moveInput;
    private bool runKeyInput;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        _animation = GetComponent<Animator>();
    }

    public void ReadInput()
    {
        moveInput = Input.GetAxis("Horizontal");
        runKeyInput = Input.GetKey(KeyCode.LeftShift);
    }

    public void Move(float walkSpeed, float runSpeed, ref bool isFacingRight)
    {
        if ((isFacingRight && moveInput < 0f) || (!isFacingRight && moveInput > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }

        float currentSpeed = runKeyInput ? runSpeed : walkSpeed;
        rb.velocity = new Vector2(moveInput * currentSpeed, rb.velocity.y);

        if (_animation != null)
        {
            _animation.SetFloat("xVelocity", Math.Abs(rb.velocity.x));
        }
    }
}