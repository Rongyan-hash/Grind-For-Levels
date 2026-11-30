using UnityEngine;
using TMPro;

public class TimerHUD : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI timerText;

    private void Update()
    {
        if(GameManager.Instance == null) return;
        float t = GameManager.Instance.ElapsedTime;
        timerText.text = FormatTime(t);
    }
    private string FormatTime(float seconds)
    {
        int m = Mathf.FloorToInt(seconds/60f);
        int s = Mathf.FloorToInt(seconds%60f);
        return $"{m:00}:{s:00}";
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
