using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Destiny : MonoBehaviour
{
    public float health;
    public float hp = 2;
    public int row;
    public int col;
    public GameStart game;
    float tGenerate;
    public float tNormalGenerate = 12.5f;
    public float tImproveGenerate = 10f;
    float timer = 0;
    public float offsetY;
    bool improve;
    public Sprite normalSprite;
    public Sprite hurtSprite;
    public Sprite improveSprite;
    public Sprite hurtimproveSprite;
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
    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        tGenerate = tNormalGenerate;
    }

    // Update is called once per frame
    void Update()
    {
        if (game.isPlaying)
            timer += Time.deltaTime;
        if (timer >= tGenerate)
        {
            Vector3 pos = new Vector3(transform.position.x, transform.position.y + offsetY, transform.position.z);
            game.GenerateSun(pos);
            timer = 0;
        }
    }
    public void JieSuan()
    {
        if (health <= 0)
        {
            game.Remove(new Vector2Int(row, col));
        }
        else if (health < hp && !improve)
        {
            //ÊÜÉË
            spriteRenderer.sprite = hurtSprite;
        }
        else if (health < hp && improve)
        {
            spriteRenderer.sprite = hurtimproveSprite;
        }
    }
    public void Hurted(float d)
    {
        health -= d;
    }
    public void Improve()
    {
        improve = true;
        tGenerate = tImproveGenerate;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (health < hp)
            spriteRenderer.sprite = hurtimproveSprite;
        else
            spriteRenderer.sprite = improveSprite;
    }
    public void Recover()
    {
        improve = false;
        tGenerate = tNormalGenerate;
        Sprite sprite;
        if (health == hp)
            sprite = normalSprite;
        else
            sprite = hurtSprite;
        spriteRenderer.sprite = sprite;
    }
}
