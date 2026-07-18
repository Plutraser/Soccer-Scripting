using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public float Speed;
    private Rigidbody enemyRb;
    private GameObject playerGoal;
    private SpawnManagerX SpawnManagerScript;

    // Start is called before the first frame update
    void Start()
    {
        SpawnManagerScript = GameObject.Find("Spawn Manager").GetComponent<SpawnManagerX>();
        Speed = Speed + (2 * SpawnManagerScript.WaveCount);
        playerGoal = GameObject.FindWithTag("PlayerGoal");
        enemyRb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        // Set enemy direction towards player goal and move there
        Vector3 lookDirection = (playerGoal.transform.position - transform.position).normalized;
        enemyRb.AddForce(lookDirection * Speed * Time.deltaTime);

    }

    private void OnCollisionEnter(Collision other)
    {
        // If enemy collides with either goal, destroy it
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
        } 
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
        }

    }

}
