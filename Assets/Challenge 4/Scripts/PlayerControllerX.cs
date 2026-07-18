using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerX : MonoBehaviour
{
    private bool isBoosted;
    private Rigidbody playerRb;
    private float speed = 500;
    private float boostSpeed = 20;
    private GameObject focalPoint;

    public ParticleSystem Smoke_Particle;
    public bool HasPowerup;
    public GameObject PowerupIndicator;
    public int PowerUpDuration = 5;

    private float normalStrength = 10; // how hard to hit enemy without powerup
    private float powerupStrength = 25; // how hard to hit enemy with powerup

    private InputSystem_Actions controls;

    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    void OnEnable()
    {
        controls.Player.Enable();
    }

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    void Update()
    {
        // Add force to player in direction of the focal point (and camera)
        float verticalInput = controls.Player.Move.ReadValue<Vector2>().y;
        playerRb.AddForce(focalPoint.transform.forward * verticalInput * speed * Time.deltaTime); 

        // Set powerup indicator position to beneath player
        PowerupIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);

        if (Input.GetButtonDown("Boost"))
        {
            isBoosted = true;
        }

    }

    void FixedUpdate()
    {
        if (isBoosted)
        {
            SpeedBoost();
        }
    }

    // If Player collides with powerup, activate powerup
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            HasPowerup = true;
            PowerupIndicator.SetActive(true);
            StartCoroutine(PowerupCooldown());
        }
    }

    // Coroutine to count down powerup duration
    IEnumerator PowerupCooldown()
    {
        yield return new WaitForSeconds(PowerUpDuration);
        HasPowerup = false;
        PowerupIndicator.SetActive(false);
    }

    // If Player collides with enemy
    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            Rigidbody enemyRigidbody = other.gameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = other.gameObject.transform.position -transform.position; 
           
            if (HasPowerup) // if have powerup hit enemy with powerup force
            {
                enemyRigidbody.AddForce(awayFromPlayer * powerupStrength, ForceMode.Impulse);
            }
            else // if no powerup, hit enemy with normal strength 
            {
                enemyRigidbody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }


        }
    }
    /// <summary>
    /// Provides the player a boost in speed in a direction.
    /// </summary>
    private void SpeedBoost()
    {
        playerRb.AddForce(focalPoint.transform.forward * boostSpeed , ForceMode.Impulse);
        Smoke_Particle.Play();
        isBoosted = false;
    }



}
