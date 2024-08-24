using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Sun : MonoBehaviour, IPointerClickHandler
{
    public int row;
    public int col;
    public GameStart game;
    public void Init(int r, int c, GameStart g)
    {
        row = r;
        col = c;
        game = g;
    }
    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        AudioManager.Instance.PlaySfx("collectMoney");
        GetComponent<Animator>().SetBool("isGain", true);
        game.RemoveSun(new Vector2Int(row, col));
    }
}
