using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NeckDevil : MonoBehaviour
{
    public float health;
    public float hp;
    public float damage;
    public int row;
    public int col;
    public GameStart game;
    bool isRepel;
    Vector2Int RepelDir;
    bool isActive = true;
    public List<GameObject> effects;
    // Update is called once per frame

    void Update()
    {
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
        effects = new();
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                var effect = Resources.Load<GameObject>("Prefabs/Danger");
                //先以地图根节点位置和大小为基准生成
                effect.transform.position = game.startPoint.position + new Vector3((col + j - 1) * game.interval, -(row + i - 1) * game.interval, 0);
                effect = Instantiate(effect, game.mapRoot.transform);
                //再将地刺置于长脖子怪节点下
                //effect.transform.parent = transform;
                effects.Add(effect);
                effect.SetActive(false);


            }

        }
    }
    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;
        for (int i = 0; i < effects.Count; i++)
        {
            effects[i].transform.position = game.startPoint.position +
                new Vector3((col + i % 3 - 1) * game.interval, -(row + i / 3 - 1) * game.interval, 0);
        }

    }
    public void UpdateThorn()
    {

        //effects = new GameObject[3, 3];
        //for (int i = 0; i < transform.childCount; i++)
        //{
        //    var effect = transform.GetChild(i).gameObject;
        //    effects[i / 3, i % 3] = effect;
        //}
        //Debug.Log(effects);
        List<Opponent> opponents = game.GetAllOpponents(gameObject, new Vector2Int(row, col));
        List<Vector2Int> opponentsPos = new();
        foreach (var opponent in opponents)
        {
            opponentsPos.Add(opponent.pos);
        }
        var sequence = DOTween.Sequence();
        if (effects.Count == 0)
        {
            sequence.SetDelay(0.5f);

        }
        sequence.OnComplete(() =>
        {
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    if (opponentsPos.Contains(new Vector2Int(row + i - 1, col + j - 1)))
                    {
                        if(!effects[3 * i + j].activeSelf)
                        {
                            effects[3 * i + j].SetActive(true);
                            effects[3 * i + j].GetComponent<Animator>().Play("idle");
                        }
                        
                    }
                    else
                    {
                        effects[3 * i + j].SetActive(false);
                    }

                }
            }
        });

        //List<GameObject> opponents = game.GetAllOpponents(gameObject, new Vector2Int(row, col));
        //int index = 0;
        //if (opponents.Count > 0)
        //{
        //    foreach (var opponent in opponents)
        //    {
        //        effects[index].transform.position = opponent.transform.position;
        //        effects[index].SetActive(true);
        //        index++;
        //    }

        //}
    }
    public void Attack()
    {
        //攻击周围八格的所有敌人
        List<Opponent> opponents = game.GetAllOpponents(gameObject, new Vector2Int(row, col));
        if (opponents.Count > 0)
        {
            foreach (var opponent in opponents)
            {
                opponent.obj.transform.DOShakePosition(0.2F, 0.6F, 2, 0f).SetDelay(0.4f);
                //effects = new GameObject[3, 3];
                //for (int i = 0; i < transform.childCount; i++)
                //{
                //    var effect = transform.GetChild(i).gameObject;
                //    effects[i / 3, i % 3] = effect;
                //}

                //攻击特效



                effects[3 * (opponent.pos.x - row + 1) + (opponent.pos.y - col + 1)].GetComponent<Animator>().SetTrigger("isHurt");



                var sequence = DOTween.Sequence();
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
        if (!(dir[0] == 0 && dir[1] == 0))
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
            foreach (var effect in effects)
            {
                Destroy(effect);
            }
            effects.Clear();
            var sequence = DOTween.Sequence();
            sequence.SetDelay(1f);
            sequence.OnComplete(() =>
            {
                game.Remove(new Vector2Int(row, col));

            });
        }

    }
}
