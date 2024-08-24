using EasyTransition;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSetting : MonoBehaviour
{
    public GameStart gameStart;

    void Start()
    {
        gameStart = GameObject.Find("GameStart").GetComponent<GameStart>();
        gameStart.setting = this.gameObject;
        gameObject.SetActive(false);
    }
    void Update()
    {
        gameStart.isPlaying = false;
    }
    public void ReturnToMenu()
    {
        AudioManager.Instance.PlaySfx("icon");
        TransitionManager.Instance.LoadScene(1, "RectangleGrid", 0);

    }
    public void RestartGame()
    {
        AudioManager.Instance.PlaySfx("icon");
        int level = gameStart.level;
        TransitionManager.Instance.LoadScene(level + 1, "RectangleGrid", 0);
    }
    public void ContinueGame()
    {
        AudioManager.Instance.PlaySfx("icon");
        gameObject.SetActive(false);
        gameStart.isPlaying = true;
    }
    public void openSetting()
    {
        AudioManager.Instance.PlaySfx("icon");
        gameObject.SetActive(true);
        gameStart.isPlaying = false;
    }
}
