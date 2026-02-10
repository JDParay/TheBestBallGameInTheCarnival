using UnityEngine;

public class GameOverUI : MonoBehaviour
{
    public CanvasGroup deathPanelGroup;

    void Start()
    {
        if (deathPanelGroup != null)
        {
            deathPanelGroup.alpha = 0;
            deathPanelGroup.interactable = false;
            deathPanelGroup.blocksRaycasts = false;
        }
    }

    void Update()
    {
        if (LifeManager.instance != null && LifeManager.instance.hearts <= 0)
        {
            ShowDeathPanel();
        }
    }

    void ShowDeathPanel()
    {
        if (deathPanelGroup.alpha < 1)
        {
            deathPanelGroup.alpha = 1;
            deathPanelGroup.interactable = true;
            deathPanelGroup.blocksRaycasts = true;
            
            Time.timeScale = 0f;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}