using UnityEngine;

public class GameUI : MonoBehaviour
{
    [SerializeField] private TimerHUD timer;
    [SerializeField] private EndPanel endPanel;

    private void Start()
    {
        endPanel.Hide();
        GameManager.Instance.GameOver += HandleGameOver;//订阅事件
    }
    private void OnDestroy()
    {
        if(GameManager.Instance != null)
        {
            GameManager.Instance.GameOver -= HandleGameOver;//退订事件
        }
    }
    private void HandleGameOver()
    {
        timer.Hide();
        endPanel.Show(GameManager.Instance.ElapsedTime);//只传数据
    }
}
