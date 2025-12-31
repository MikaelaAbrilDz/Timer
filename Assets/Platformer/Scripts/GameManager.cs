using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [HideInInspector] public float time;
    [HideInInspector] public bool won;
    [SerializeField] TextMeshProUGUI timer;
    public void Start()
    {
        time = 15;
    }
    private void Update()
    {
        if (!won) time = Mathf.Clamp(time - Time.deltaTime, 0, 100000);
        timer.text = Mathf.CeilToInt(time).ToString() + "." + Mathf.CeilToInt((time%1)*1000).ToString();

        if (time == 0) LoseGame();
    }
    public void AddTime(float timeToAdd)
    {
        time += timeToAdd;
    }
    public void WinGame(float delay)
    {
        won = true;
        Invoke(nameof(WinGameFr), delay);
    }
    private void WinGameFr()
    {
        SceneManager.LoadScene(1);
    }
    private void LoseGame()
    {
        SceneManager.LoadScene(0);
    }
}
