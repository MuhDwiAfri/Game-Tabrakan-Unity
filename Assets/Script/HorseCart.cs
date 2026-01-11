using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HorseCart : MonoBehaviour
{
    public float speed = 10f;     
    public float maxDistance = 50f; 
    public GameObject gameOverUI; // [BARU] Drag objek "GameOver" (dari Hierarchy) ke slot ini di Inspector
    
    private Vector3 startPosition;
    private bool isRunning = true;

    void Start()
    {
        startPosition = transform.position;
        // Pastikan UI Game Over mati saat mulai
        if (gameOverUI != null) gameOverUI.SetActive(false); 
    }

    void Update()
    {
        if (isRunning)
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
            if (Vector3.Distance(startPosition, transform.position) > maxDistance)
            {
                transform.position = startPosition;
            }
        }
    }

    // [BARU] Fungsi Deteksi Tabrakan
    private void OnCollisionEnter(Collision collision)
    {
        // Pastikan objek yang menabrak memiliki Tag "Player"
        if (collision.gameObject.CompareTag("Player"))
        {
            // Munculkan tulisan Game Over
            if (gameOverUI != null) 
            {
                gameOverUI.SetActive(true);
            }
            
            HentikanKuda(); // Hentikan kuda saat menabrak
        }
    }

    public void HentikanKuda()
    {
        isRunning = false;
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}