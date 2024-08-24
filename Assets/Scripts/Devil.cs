using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Devil : MonoBehaviour
{
    public float health;
    public float hp;
    public float damage;
    public int row;
    public int col;
    public GameStart game;
    bool isAutoMove;
    bool isRepel;
    Vector2Int RepelDir;
    bool isActive = true;

    // Update is called once per frame
    void Update()
    {
        if (isAutoMove && !game.isAttack && health > 0)
        {
            isAutoMove = false;
            game.AutoMove(gameObject, new Vector2Int(row, col));

        }
        if (isRepel && !game.isAttack && health > 0)
        {
            isRepel = false;
            game.Repel(gameObject, new Vector2Int(row, col), RepelDir);

        }
    }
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
    public void Attack()
    {
        var opponent = game.GetOpponent(gameObject, new Vector2Int(row, col));
        if (opponent != null)
        {
            var pos = transform.position;
            if (pos.x < opponent.obj.transform.position.x)
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
            GetComponent<Animator>().SetTrigger("isAttack");
            opponent.obj.transform.DOShakePosition(0.2F, 0.6F, 2, 0f).SetDelay(0.4f);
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
                    method.Invoke(script, new object[] { damage });
                }
            }
        }
        else
        {
            isAutoMove = true;
        }


    }
    // Start is called before the first frame update

    public void JieSuan()
    {
        if (health <= 0)
        {
            Die();
        }
    }
    public void Hurted(float d, Vector2Int dir)
    {
        health -= d;
        if (dir!= Vector2Int.zero)
        {
            isRepel = true;
            RepelDir = dir;
        }
    }
    public void Die()
    {
        if (isActive)
        {
            isActive = false;
            GetComponent<Animator>().SetTrigger("isDeath");
            var sequence = DOTween.Sequence();
            sequence.SetDelay(1f);
            sequence.OnComplete(() =>
            {
                game.Remove(new Vector2Int(row, col));

            });
        }

    }
}
