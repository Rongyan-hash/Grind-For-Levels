using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class EndPanel : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI resultText;
    [SerializeField]
    private Button restartButton;

    public void Show(float seconds)
    {
        int m = Mathf.FloorToInt(seconds/60f);
        int s = Mathf.FloorToInt(seconds%60f);
        resultText.text = $"存活{m:00}:{s:00}";
        gameObject.SetActive(true);
    }
    public void Hide()
    {
        gameObject.SetActive(false);
    }
}
