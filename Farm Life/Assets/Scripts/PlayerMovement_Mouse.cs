using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.PlayerLoop;
using System.Collections;
using System.Collections.Generic;

public class PlayerMovement_Mouse : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 5f;

    private Vector2 targetPosition;
    private Vector2 movement;
    private bool isMoving = false;

    public Animator animator;
    void Update()
    {
        if (Input.GetMouseButton(0)) // Left mouse button is held down
        {
            targetPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            isMoving = true;
        }

        movement = (targetPosition - rb.position).normalized;
        animator.SetFloat("Horizontal", movement.x);
        animator.SetFloat("Vertical", movement.y);
        animator.SetFloat("Speed", isMoving? 1 : 0);

    }
    private void FixedUpdate()
    {
        if (isMoving == true)
        {
            rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);

            if (Vector2.Distance(rb.position, targetPosition) <= 0.2f)
            {
                isMoving = false;
                Debug.Log("Toi noi roi");
            }
        }
    }
}