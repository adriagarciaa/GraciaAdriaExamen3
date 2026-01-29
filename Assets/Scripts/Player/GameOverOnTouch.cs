using UnityEngine;

public class GameOverOnTouch : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Enemy"))
        {
            GameOver();
        }
    }

    void GameOver()
    {
        Debug.Log("GAME OVER");

        // Opción simple: parar el juego
        Time.timeScale = 0f;

        // Opción alternativa (si prefieres):
        // SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
