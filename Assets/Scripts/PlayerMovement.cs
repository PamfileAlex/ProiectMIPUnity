using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    public CharacterController controller;
    public float speed = 12f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;
    public bool doubleJump = false;
    public bool activeDoubleJump = false;
    public bool doubleSpeed = false;

    public float _pressTime;
    public const float _pressTimeTollerance = 0.1f;

    Vector3 velocity;
    bool isGrounded;

    void Update()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
            activeDoubleJump = false;
        }

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(move * speed * Time.deltaTime);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            Debug.Log("Single jump is active");
        }
        else if (Input.GetButtonDown("Jump") && doubleJump && !activeDoubleJump)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            activeDoubleJump = true;
            Debug.Log("Double jump is active");
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (_pressTime < _pressTimeTollerance)
            {
                _pressTime += Time.deltaTime;
            }
            else if (doubleSpeed == true)
            {
                controller.Move(move * (speed * 1.5f) * Time.deltaTime);
            }
        }
        else if (Input.GetKeyUp(KeyCode.LeftShift))
        {
            if (_pressTime < _pressTimeTollerance)
            {
                doubleSpeed = false;
                controller.Move(move * speed * Time.deltaTime);
            }
            _pressTime = 0f;
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.gameObject.name == "JumpPowerCube")
        {
            doubleJump = true;
            Destroy(collisionInfo.gameObject);
        }
        if (collisionInfo.gameObject.name == "SpeedPowerCube")
        {
            doubleSpeed = true;
            Destroy(collisionInfo.gameObject);
        }
    }
}
