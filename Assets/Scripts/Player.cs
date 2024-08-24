using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Player : MonoBehaviour
{
    public float health;
    public float hp = 2;
    public int row;
    public int col;
    public GameStart game;
    //bool improved = false;

 
    public void Init(int r, int c, GameStart g)
    {
        row = r;
        col = c;
        game = g;
        health = hp;
    }
    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;
    }
    // Start is called before the first frame update

    public void JieSuan()
    {
        if (health <= 0)
        {
            AudioManager.Instance.PlayMusic("end");
            AudioManager.Instance.musicSource.loop = false;
            Camera cam = Camera.main;
            var startPos = cam.transform.position;
            var target = transform.position;
            target.z = -10;
            target.y += 0.3f;
            var sequence = DOTween.Sequence();
            GameObject canvas = GameObject.Find("front");
            canvas.SetActive(false);
            sequence.Append(cam.transform.DOMove(target, 0.5f)).Join(cam.DOOrthoSize(1, 0.5f));
            sequence.InsertCallback(0.5f,() =>
            {
                GetComponent<Animator>().SetTrigger("isDeath");
            });
            sequence.AppendInterval(2f);
            sequence.Append(cam.transform.DOMove(startPos, 0.5f)).Join(cam.DOOrthoSize(5, 0.5f));
            sequence.OnComplete(() =>
            {
                canvas.SetActive(true);
                game.Remove(new Vector2Int(row, col));
                game.isPlaying = false;
                game.gameOver = true;
            });

        }
        else if (health < hp)
        {

        }

    }
    public void Hurted(float d)
    {
        health -= d;
    }
}
