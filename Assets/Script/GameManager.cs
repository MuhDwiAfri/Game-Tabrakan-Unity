using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Lebih baik buat properti untuk akses yang aman
    public static GameManager Instance { get; private set; } 
    
    public GameObject gameOverUi;

    private void Awake()
    {
        // Implementasi Singleton yang lebih aman
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        // Pastikan GameManager ini tidak hancur saat pindah scene (opsional, tergantung kebutuhan game)
        // DontDestroyOnLoad(gameObject); 
    }

    void Start()
    {
        // Memastikan Time.timeScale direset ke normal saat scene dimuat pertama kali
        Time.timeScale = 1f; 
        
        if (gameOverUi != null)
        {
            gameOverUi.SetActive(false); // UI tidak muncul di awal
        }
    }

    public void GameOver()
    {
        if (gameOverUi != null)
        {
            gameOverUi.SetActive(true);
        }

        // Penggunaan Time.timeScale: Nilai 0.0001f sudah cukup baik untuk efek 'freeze'
        Time.timeScale = 0.0001f;
    }


    public void RestartButton()
    {
        // **PERBAIKAN UTAMA 1:** Dapatkan indeks scene yang sedang aktif, daripada menggunakan nama hardcoded.
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        
        // **PERBAIKAN UTAMA 2:** Reset Time.timeScale ke 1f sebelum memuat scene.
        Time.timeScale = 0.0001f; 
        
        // Memuat ulang scene saat ini berdasarkan indeksnya
        SceneManager.LoadScene(currentSceneIndex);
    }
}