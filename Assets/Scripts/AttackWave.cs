using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.EventSystems;

public class AttackWave : MonoBehaviour
{
    GameStart game;
    // Start is called before the first frame update
    void Start()
    {
        game = GameObject.Find("GameStart").GetComponent<GameStart>();
    }

    // Update is called once per frame
    void Update()
    {
        //获取当前动画机状态
        AnimatorStateInfo state = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        if (state.IsName("AttackEffect"))
        {
            //获取动画播放进度
            if (state.normalizedTime > 0.95f)
            {
                Destroy(gameObject);
            }
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (game.mapObject.enemySides.Contains(collision.gameObject)/*collision.gameObject.tag == "Devil"*/)
        {
            //collision.gameObject.GetComponent<Animator>().SetTrigger("isDeath");
            var scripts = collision.gameObject.GetComponents<MonoBehaviour>();
            foreach (var script in scripts)
            {
                //获取脚本类型
                var scriptType = script.GetType();
                //获取对应方法
                var method = scriptType.GetMethod("Die");
                if (method != null)
                {
                    //使用反射调用方法
                    method.Invoke(script, new object[] { });
                }
            }
        }
    }
    //private void OnCollisionEnter2D(Collision2D collision)
    //{
        
    //}
}
