using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIActTimes : MonoBehaviour
{
    public int xingdongdian;
    public float juli;
    List<Transform> lst = new List<Transform>();
    public Transform startPoint;
    // Start is called before the first frame update
    void Start()
    {
        foreach (Transform child in transform)
        {
            lst.Add(child);
            child.gameObject.SetActive(false);
        }
        for (int i = 0; i < 5; i++)
        {
            var child = lst[i].gameObject.transform;
            child.position = new Vector3(startPoint.position.x + i * juli, startPoint.position.y, 0);
        }
        for (int i = 5; i < 10; i++)
        {
            var child = lst[i].gameObject.transform;
            child.position = new Vector3(startPoint.position.x + (i-5) * juli, startPoint.position.y, -1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        xingdongdian = GameObject.Find("GameStart").gameObject.GetComponent<GameStart>().actTimes;
        for (int i = 0; i < 5; i++)
        {
            lst[i].gameObject.SetActive(true);
        }
        for (int i = 0; i < xingdongdian; i++)
        {
            lst[i+5].gameObject.SetActive(true);
        }
        for (int i = xingdongdian+5; i < 10; i++)
        {
            lst[i].gameObject.SetActive(false);
        }

    }
}