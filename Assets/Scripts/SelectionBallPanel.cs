using UnityEngine;
using TMPro;

public class BallTooltip : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text ballNameText;
    public TMP_Text massText;
    public TMP_Text bounceText;
    public TMP_Text scoreText;

    public void ShowTooltip(BallData data)
    {
        panel.SetActive(true);

        ballNameText.text = $"Ball: {data.ballName}";
        massText.text = $"Mass: {data.mass}";
        bounceText.text = $"Bounce: {(data.canBounce ? "Yes" : "No")}";
        scoreText.text = $"Base Score: {data.baseScore}";
    }

    public void HideTooltip()
    {
        panel.SetActive(false);
    }
}
