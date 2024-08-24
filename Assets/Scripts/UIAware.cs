using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAware : MonoBehaviour
{
    public Image shamask;
    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < transform.childCount; i++)
        {
            if (i % 2 == 1)
                transform.GetChild(i).gameObject.SetActive(false);

        }

    }

    // Update is called once per frame
    void Update()
    {
        float timerAddAct = GameObject.Find("GameStart").gameObject.GetComponent<GameStart>().timerAttack;
        float tAddAct = GameObject.Find("GameStart").gameObject.GetComponent<GameStart>().tAddAct;
        shamask.fillAmount = (10 - timerAddAct) / tAddAct;
        int i = GameObject.Find("GameStart").GetComponent<GameStart>().aware;
        if (i > 0)
        {
            transform.GetChild(i * 2 - 1).gameObject.SetActive(true);
            transform.GetChild(i * 2 - 2).gameObject.SetActive(false);
        }

    }
}
