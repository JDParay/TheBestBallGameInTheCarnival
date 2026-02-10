using UnityEngine;

public class BallCollision : MonoBehaviour
{
    private bool hitSomething = false;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Pin"))
        {
            hitSomething = true;
        }

        if (collision.gameObject.layer == LayerMask.NameToLayer("Lose"))
        {
            if (!hitSomething)
            {
                LifeManager.instance.RemoveHeart();
            }

            Destroy(gameObject, 0.5f);
        }
    }
}