using System;
using Unity.VisualScripting;
using UnityEngine;

public class MarioMovement : MonoBehaviour
{
    public float speed = 6f;
    public float gravity = -25f;
    public float jumpHeight = 4f;
    public float turnSmoothTime = 0.1f;
    public Transform cam;
    public int score = 0;
    public bool gameProcess = true;

    float turnSmoothVelocity;
    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;
    private Animator animator;
    AudioManager audioManager;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        animator = GetComponent<Animator>();
        audioManager = GameObject.FindGameObjectWithTag("Audio").GetComponent<AudioManager>();
    }

    void Update()
    {
        isGrounded = characterController.isGrounded;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized;

        if (!gameProcess)
        {
            animator.SetBool("IsRunning", false);
            velocity.y += gravity * Time.deltaTime;

            characterController.Move(velocity * Time.deltaTime);
        }
        else
        {
            if (moveX != 0 || moveZ != 0)
                animator.SetBool("IsRunning", true);
            else
                animator.SetBool("IsRunning", false);

            if (direction.magnitude >= 0.1f)
            {
                float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
                float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSmoothVelocity, turnSmoothTime);
                transform.rotation = Quaternion.Euler(0f, angle, 0f);

                Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
                characterController.Move(moveDir.normalized * speed * Time.deltaTime);
            }

            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }

            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                audioManager.PlaySFX(audioManager.jump);
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            velocity.y += gravity * Time.deltaTime;

            characterController.Move(velocity * Time.deltaTime);
        }
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Coin")
        {
            audioManager.PlaySFX(audioManager.coin);
            score+=200;
            Destroy(other.gameObject);
        }

        if (other.tag == "AntiCoin")
        {
            audioManager.PlaySFX(audioManager.coin);
            score -= 200;
            Destroy(other.gameObject);
        }

        if (other.tag == "Finish")
        {
            audioManager.musicSource.Stop();
            audioManager.PlaySFX(audioManager.finish);
            gameProcess = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Enemy");
        }
    }
}