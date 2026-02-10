using UnityEngine;
using UnityEngine.UI; // Required for RawImage

public class LifeManager : MonoBehaviour
{
    public static LifeManager instance;

    public int hearts = 3;
    
    [Header("UI References")]
    public RawImage[] heartIcons; 

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    public void RemoveHeart()
    {
        if (hearts <= 0) return;

        hearts--;
        
        if (hearts < heartIcons.Length)
        {
            heartIcons[hearts].enabled = false; 
        }

        if (hearts <= 0)
            GameOver();
    }

    void GameOver()
    {
        Debug.Log("💀 GAME OVER");
    }
}