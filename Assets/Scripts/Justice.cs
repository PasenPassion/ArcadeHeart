using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;

public class Justice : MonoBehaviour
{
    [Header("1正义2力量3高塔")]
    public int role;
    public float health;
    public float hp = 2;
    float damage;
    public float NormalDamage = 2;
    public float ImproveDamage = 3;
    public int row;
    public int col;
    bool improve;
    public GameStart game;
    public Sprite normalSprite;
    public Sprite hurtSprite;
    public Sprite improveSprite;
    public Sprite hurtimproveSprite;
    SpriteRenderer spriteRenderer;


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
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        damage = NormalDamage;
    }


    public void Attack()
    {
        if (role == 1 || role == 2)
        {
            //攻击相邻四格的一个敌人


            var opponent = game.GetOpponent(gameObject, new Vector2Int(row, col));
            if (opponent != null)
            {
                opponent.obj.transform.DOShakePosition(0.2F, 0.6F, 2, 0f).SetDelay(0.4f);
                GameObject effect = null;


                var pos = transform.position;
                var sequence = DOTween.Sequence();
                sequence.AppendCallback(() =>
                {
                    if (role == 1)
                        effect = Resources.Load<GameObject>("Prefabs/JusticeAttack");
                    else if (role == 2)
                        effect = Resources.Load<GameObject>("Prefabs/PowerAttack");
                    effect = Instantiate(effect, opponent.obj.transform.position, Quaternion.identity);
                });
                sequence.Append(transform.DOMove(opponent.obj.transform.position, 0.1f));

                sequence.Append(transform.DOMove(pos, 0.2f));
                sequence.AppendInterval(0.2f);
                sequence.AppendCallback(() => Destroy(effect));
                var scripts = opponent.obj.GetComponents<MonoBehaviour>();
                foreach (var script in scripts)
                {
                    //获取脚本类型
                    var scriptType = script.GetType();
                    //获取对应方法
                    var method = scriptType.GetMethod("Hurted");
                    if (method != null)
                    {
                        //使用反射调用方法
                        if (role == 1)
                            method.Invoke(script, new object[] { damage, Vector2Int.zero });
                        else if (role == 2)
                            method.Invoke(script, new object[] { damage, new Vector2Int(opponent.pos[1] - col,opponent.pos[0] - row) });
                    }
                }
            }
        }
        else if (role == 3)
        {
            //攻击周围八格的所有敌人
            List<Opponent> opponents = game.GetAllOpponents(gameObject, new Vector2Int(row, col));
            if (opponents.Count > 0)
            {
                foreach (var opponent in opponents)
                {
                    opponent.obj.transform.DOShakePosition(0.2F, 0.6F, 2, 0f).SetDelay(0.4f);
                    GameObject effect = null;
                    var sequence = DOTween.Sequence();
                    sequence.AppendCallback(() =>
                    {
                        effect = Resources.Load<GameObject>("Prefabs/TowerAttack");
                        effect = Instantiate(effect, opponent.obj.transform.position, Quaternion.identity);
                    });
                    sequence.AppendInterval(0.4f);
                    sequence.AppendCallback(() => Destroy(effect));
                    var scripts = opponent.obj.GetComponents<MonoBehaviour>();
                    foreach (var script in scripts)
                    {
                        //获取脚本类型
                        var scriptType = script.GetType();
                        //获取对应方法
                        var method = scriptType.GetMethod("Hurted");
                        if (method != null)
                        {
                            //使用反射调用方法
                            method.Invoke(script, new object[] { damage, Vector2Int.zero });
                        }
                    }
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
        else if (health < hp && !improve)
        {
            //受伤
            //Sprite sprite = Resources.Load<Sprite>("Arts/Role/" + gameObject.tag + "/" + gameObject.tag + "_hurt");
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
        damage = ImproveDamage;
        //Sprite sprite = Resources.Load<Sprite>("Arts/Role/" + gameObject.tag + "/" + gameObject.tag + "_improve");
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (health < hp)
            spriteRenderer.sprite = hurtimproveSprite;
        else
            spriteRenderer.sprite = improveSprite;
    }
    public void Recover()
    {
        improve = false;
        damage = NormalDamage;
        Sprite sprite;
        if (health == hp)
            sprite = normalSprite;
        else
            sprite = hurtSprite;
        spriteRenderer.sprite = sprite;
    }
}
