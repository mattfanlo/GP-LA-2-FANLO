using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int points = 1;
    public AudioClip destroySound; // assign in Inspector

    public void TakeHit()
    {
        // Add score
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.AddScore(points);
        }

        // Play sound
        if (destroySound != null)
        {
            AudioSource.PlayClipAtPoint(destroySound, transform.position);
        }

        // Destroy enemy
        Destroy(gameObject);
    }
}
