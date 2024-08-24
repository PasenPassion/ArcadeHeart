using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackEffect : MonoBehaviour
{
    
    void Update()
    {
        //获取当前动画机状态
        AnimatorStateInfo state = GetComponent<Animator>().GetCurrentAnimatorStateInfo(0);
        if (state.IsName("Attack"))
        {
            //获取动画播放进度
            if (state.normalizedTime > 0.95f)
            {
                Destroy(gameObject);
            }
        }
    }
}
