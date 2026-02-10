using UnityEngine;
using System.Collections; // Required for Coroutines

public class UIStateController : MonoBehaviour
{
    [Header("Canvas Groups")]
    [SerializeField] private CanvasGroup menuCanvasGroup;
    [SerializeField] private CanvasGroup playCanvasGroup;

    [SerializeField] private AudioSource backgroundMusic;

    private void Start()
    {
        SetCanvasState(menuCanvasGroup, true);
        SetCanvasState(playCanvasGroup, false);
        
        StartCoroutine(PauseMusicOnStart());
    }

    private IEnumerator PauseMusicOnStart()
    {
        yield return new WaitForEndOfFrame();

        if (backgroundMusic != null)
        {
            backgroundMusic.Pause();
        }
        Time.timeScale = 0f;
    }

    public void StartGameUI()
    {
        Time.timeScale = 1f;
        SetCanvasState(menuCanvasGroup, false);
        SetCanvasState(playCanvasGroup, true);

        if (backgroundMusic != null)
        {
            backgroundMusic.UnPause(); 
        }
    }

    private void SetCanvasState(CanvasGroup group, bool isActive)
    {
        if (group == null) return;
        group.alpha = isActive ? 1f : 0f;
        group.interactable = isActive;
        group.blocksRaycasts = isActive;
    }
}