using UnityEngine;

public class PinCollisionForPins : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip impactSound;
    [Range(0, 1)] public float volume = 1f;

    private void OnCollisionEnter(Collision collision)
    {
        bool hitBall = collision.gameObject.CompareTag("Player");
        bool hitPin = collision.gameObject.layer == LayerMask.NameToLayer("Pin");

        if (hitPin)
        {
            if (impactSound != null)
            {
                audioSource.PlayOneShot(impactSound);
            }

            ScoreManager.instance.AddScore(5);
            this.enabled = false;
        } else if (hitBall)
        {
            if (impactSound != null)
            {
                audioSource.PlayOneShot(impactSound);
            }

            ScoreManager.instance.AddScore(5);
        }
    }
}