using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerControl : MonoBehaviour
{
    public float speed = 5f;
    private CharacterController controller;
    private Vector3 velocity;

    public float jumpHeight = 2f;

    public float gravity = -9.81f;

    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundMask;
    private bool isGrounded;
    // Start is called before the first frame update
    void Start()
    {
        controller =
               GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        isGrounded =
            Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y > 0);
        {
            velocity.y = -2f;
        }
        float x =
              Input.GetAxis("Horizontal");
        float z =
            Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed *  Time.deltaTime);

        if (Input.GetButtonDown("Jump")
            && isGrounded)
        {
            velocity.y =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
        controller.Move(velocity * Time.deltaTime);

        Debug.Log("Grounded: " +
            isGrounded);
        Debug.DrawRay(groundCheck.position, Vector3.down * groundDistance, Color.red);
    }
    void FixedUpdate()
    {
        if (isGrounded && velocity.y < 0);
        {
            velocity.y = -2f;
        }
    }
}
