using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance {get; private set;}
    public float ElapsedTime {get; private set;}
    public bool IsGameOver {get; private set;}

    public event System.Action GameOver;

    private void Awake()
    {
        Instance = this;
    }
    private void OnDestroy()
    {
        if(Instance == this) Instance = null;
    }
    private void Update()
    {
        if(IsGameOver) return;
        ElapsedTime += Time.deltaTime;
    }
    public void EndGame()
    {
        if(IsGameOver) return;
        IsGameOver = true;
        GameOver?.Invoke();
    }
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
