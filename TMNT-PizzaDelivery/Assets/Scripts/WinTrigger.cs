using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [Header("Scene Settings")]
    [Tooltip("Exact name of the win scene in Assets > Scenes.")]
    [SerializeField] private string winSceneName = "YouWin";

    private bool hasWon;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasWon) return;

        if (other.CompareTag("Player"))
        {
            hasWon = true;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.StopScoring();
            }

            SceneManager.LoadScene(winSceneName);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasWon) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            hasWon = true;

            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.StopScoring();
            }

            SceneManager.LoadScene(winSceneName);
        }
    }
}