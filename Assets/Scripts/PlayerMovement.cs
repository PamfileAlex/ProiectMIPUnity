using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public float duration = 2.0f;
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

    public Gun gunObject;
    public float updatedDamage = 15f;

    public float _pressTime;
    public const float _pressTimeTollerance = 0.1f;

    Vector3 velocity;
    bool isGrounded;

    public Text textObjectDoubleJump;
    public Text textObjectDoubleSpeed;
    public Text textObjectDoubleDamage;
    private float timeToAppear = 2f;
    private float timeWhenDisappear;

    public int targetsRemaining = 0;

    void Awake()
    {
        textObjectDoubleJump = GameObject.Find("DoubleJumpText").GetComponent<UnityEngine.UI.Text>();
        textObjectDoubleSpeed = GameObject.Find("DoubleJumpSpeed").GetComponent<UnityEngine.UI.Text>();
        textObjectDoubleDamage = GameObject.Find("DoubleJumpDamage").GetComponent<UnityEngine.UI.Text>();
    }

    public void EnableDoubleJumpText()
    {
        textObjectDoubleJump.enabled = true;
        timeWhenDisappear = Time.time + timeToAppear;
        textObjectDoubleJump.CrossFadeAlpha(0.0f, 2f, false);
    }

    public void EnableDoubleSpeedText()
    {
        textObjectDoubleSpeed.enabled = true;
        timeWhenDisappear = Time.time + timeToAppear;
        textObjectDoubleSpeed.CrossFadeAlpha(0.0f, 2f, false);
    }

    public void EnableDoubleDamageText()
    {
        textObjectDoubleDamage.enabled = true;
        timeWhenDisappear = Time.time + timeToAppear;
        textObjectDoubleDamage.CrossFadeAlpha(0.0f, 2f, false);
    }

    void Start()
    {
      
    }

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

        if (textObjectDoubleJump.enabled && (Time.time >= timeWhenDisappear))
        {
            textObjectDoubleJump.enabled = false;
        }

        if (textObjectDoubleSpeed.enabled && (Time.time >= timeWhenDisappear))
        {
            textObjectDoubleSpeed.enabled = false;
        }

        if (textObjectDoubleDamage.enabled && (Time.time >= timeWhenDisappear))
        {
            textObjectDoubleDamage.enabled = false;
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
        if (collisionInfo.gameObject.tag == "JumpPowerUp")
        {
            doubleJump = true;
            EnableDoubleJumpText();
            Destroy(collisionInfo.gameObject);
        }
        else if (collisionInfo.gameObject.tag == "SpeedPowerUp")
        {
            doubleSpeed = true;
            EnableDoubleSpeedText();
            Destroy(collisionInfo.gameObject);
        }
        else if (collisionInfo.gameObject.tag == "GunPowerUp")
        {
            gunObject.UpdateDamage(updatedDamage);
            EnableDoubleDamageText();
            Destroy(collisionInfo.gameObject);
        }
    }
}