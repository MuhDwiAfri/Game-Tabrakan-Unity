using UnityEngine;

public class BusRun : MonoBehaviour
{
    public float speed = 40f; 	  // Ganti dari 5f ke 40f (sesuai gambar)
    public float maxDistance = 50f; // Ganti dari 100f ke 50f (sesuai gambar)
    private Vector3 startPosition;
    
    // VARIABEL BARU
    private bool isRunning = true; // Status bus berjalan atau tidak
    // ---

    void Start()
    {
        startPosition = transform.position; 
    }

    void Update()
    {
        // HANYA bergerak jika isRunning == true
        if (isRunning)
        {
            // Gerak lurus ke depan berdasarkan arah lokal (Vector3.left)
            transform.Translate(Vector3.forward * speed * Time.deltaTime);

            // Looping posisi (opsional)
            if (Vector3.Distance(startPosition, transform.position) > maxDistance)
            {
                transform.position = startPosition;
            }
        }
    }

    // FUNGSI BARU yang dipanggil saat tabrakan
    public void HentikanBus()
    {
        // Hentikan pergerakan di Update
        isRunning = false;

        // Berikan sedikit dorongan ke depan (simulasi berhenti beberapa cm)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            // Dorongan yang sangat kecil dan cepat
            float stopImpulse = 0.5f; 
            rb.velocity = transform.forward * stopImpulse; 
            
            // Tambahkan sedikit waktu tunda untuk memastikan bus benar-benar berhenti
            Invoke("ForceStop", 0.1f);
        }
    }

    // Hentikan paksa semua pergerakan (velocity)
    private void ForceStop()
    {
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}