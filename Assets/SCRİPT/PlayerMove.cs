using Boxophobic.Utils;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    public FixedJoystick joystick;
    public float SpeedMove = 5f;
    private CharacterController controller;
    private AudioSource audioSource;

    public AudioClip defaultFootstep;
    public AudioClip woodFootstep;
    public AudioClip grassFootstep;
    public AudioClip stoneFootstep;
    public LayerMask groundLayer;

    private float stepTimer = 0f;
    public float stepInterval = 0.5f;

    private bool isDriving = false;
    private GameObject currentCar;

    public Camera playerCamera;
    public Camera carCamera;
    public GameObject enterCarButton;
    public GameObject exitCarButton;

    private float bobbingSpeed = 6f;
    private float bobbingAmount = 0.05f;
    private float bobbingTimer = 0f;
    private Vector3 cameraInitialPosition;

    private Vector3 velocity;
    public float gravity = -9.81f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (controller == null)
        {
            Debug.LogError("CharacterController bileþeni eksik! Lütfen Player nesnesine ekleyin.");
        }

        audioSource = GetComponent<AudioSource>();
        cameraInitialPosition = playerCamera.transform.localPosition;

        enterCarButton.SetActive(false);
        exitCarButton.SetActive(false);
    }

    void Update()
    {
        if (!isDriving)
        {
            Vector3 move = transform.right * joystick.Horizontal + transform.forward * joystick.Vertical;

            if (controller != null)
            {
                controller.Move(move * SpeedMove * Time.deltaTime);
            }

            if (controller != null && controller.isGrounded)
            {
                velocity.y = 0f; // Yere yapýþmasýný saðlar
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
            }

            if (controller != null)
            {
                controller.Move(velocity * Time.deltaTime);
            }

            if (move.magnitude > 0.1f && controller != null && controller.isGrounded)
            {
                stepTimer += Time.deltaTime;
                if (stepTimer >= stepInterval)
                {
                    PlayFootstepSound();
                    stepTimer = 0f;
                }
                ApplyHeadBobbing();
            }
            else
            {
                stepTimer = 0f;
                ResetHeadBobbing();
            }
        }
    }

    void ApplyHeadBobbing()
    {
        bobbingTimer += Time.deltaTime * bobbingSpeed;
        float bobbingOffset = Mathf.Sin(bobbingTimer) * bobbingAmount;
        playerCamera.transform.localPosition = cameraInitialPosition + new Vector3(0, bobbingOffset, 0);
    }

    void ResetHeadBobbing()
    {
        bobbingTimer = 0f;
        playerCamera.transform.localPosition = cameraInitialPosition;
    }

    void PlayFootstepSound()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, Vector3.down, out hit, 1.5f, groundLayer))
        {
            AudioClip footstepSound = defaultFootstep;

            switch (hit.collider.tag)
            {
                case "Wood":
                    footstepSound = woodFootstep;
                    break;
                case "Grass":
                    footstepSound = grassFootstep;
                    break;
                case "Stone":
                    footstepSound = stoneFootstep;
                    break;
            }

            audioSource.PlayOneShot(footstepSound);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            currentCar = other.gameObject;
            enterCarButton.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            currentCar = null;
            enterCarButton.SetActive(false);
        }
    }

    public void EnterCar()
    {
        if (currentCar != null)
        {
            isDriving = true;
            gameObject.SetActive(false);
            currentCar.GetComponent<CarController>().EnableControl(true);
            playerCamera.gameObject.SetActive(false);
            carCamera.gameObject.SetActive(true);
            enterCarButton.SetActive(false);
            exitCarButton.SetActive(true);
        }
    }

    public void ExitCar()
    {
        if (isDriving)
        {
            isDriving = false;
            gameObject.SetActive(true);
            currentCar.GetComponent<CarController>().EnableControl(false);
            transform.position = currentCar.transform.position + new Vector3(2, 0, 0);
            playerCamera.gameObject.SetActive(true);
            carCamera.gameObject.SetActive(false);
            exitCarButton.SetActive(false);
            enterCarButton.SetActive(true);
        }
    }
}
