using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Test : MonoBehaviour
{
    public GameObject _obj;
    //public List<GameObject> _list = new List<GameObject>();
    //enum role
    //{
    //    player,
    //    WanDou,
    //    JiangShi
    //};
    // Start is called before the first frame update
    void Start()
    {
        //GameObject[]  obj = null;
        ////Debug.Log(obj[0]);
        //if(obj[0])
        //{
        //    Debug.Log("obj[0] is not null");
        //}
        //List<int> list = new List<int>();
        //list.Add(5);
        //list.Add(2);
        //list.Add(3);
        ////list.Sort((a, b) => a.CompareTo(b));
        //Debug.Log(list[0].CompareTo(list[1]));
        //GameObject obj = _obj;
        //GameObject obj2 = obj;
        //obj=null;
        //Debug.Log(obj2);

    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.A))
        {
            _obj.GetComponent<Animator>().Play("Hurt.idle");
        }
        if (Input.GetKeyDown(KeyCode.S))
        {
            _obj.GetComponent<Animator>().Play("Hurt");
        }
    }
}
