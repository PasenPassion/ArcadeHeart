using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DaoDiaoRen : MonoBehaviour
{
    public float health;
    public float hp = 2;
    public int row;
    public int col;
    public GameStart game;
    public float tGenerate = 20f;
    float timer = 0;
    [Header("最大产出次数")]
    public int maxTimes = 1;
    int times = 0;
    SpriteRenderer spriteRenderer;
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
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

    }
    void Update()
    {
        if (times < maxTimes)
        {
            timer += Time.deltaTime;
            if (timer >= tGenerate)
            {
                timer = 0;
                times++;
                GetComponent<Animator>().SetBool("isProduce", true);
                game.GenerateAware(transform.position);
                if (times >= maxTimes)
                {
                    
                    game.Remove(new Vector2Int(row, col));
                }
            }
        }
    }
    public void JieSuan()
    {
        if (health <= 0)
        {
            game.Remove(new Vector2Int(row, col));
        }
        else if (health < hp)
        {
            //受伤
        }

    }
    public void Hurted(float d)
    {
        health -= d;
    }
}
