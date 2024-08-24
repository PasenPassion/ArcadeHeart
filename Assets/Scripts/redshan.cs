using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class redshan : MonoBehaviour
{
    // Start is called before the first frame update
    public Image hongshan;
    public float redtime;
    public float jiange;
    void Start()
    {
        Color color=hongshan.GetComponent<Image>().color;
        color.a = 0;
        hongshan.GetComponent<Image>().color = color;
        redtime = 7;
        this.GetComponent<Image>().alphaHitTestMinimumThreshold=0.1f;
    }

    // Update is called once per frame
    void Update()
    {
        Color color = hongshan.GetComponent<Image>().color;
        float redtimer=GameObject.Find("GameStart").gameObject.GetComponent<GameStart>().timerAttack;
        if (redtimer >= redtime)
        {
            jiange = redtimer - redtime;
            
            if (jiange < 1)
            {
                if (jiange <= 0.5)
                {
                    color.a = jiange * 2;
                    hongshan.GetComponent<Image>().color = color;
                }
                else
                {
                    color.a = 2 - (jiange * 2);
                    hongshan.GetComponent<Image>().color = color;
                }
            }
            else if (jiange < 2)
            {
                jiange -= 1;
                if (jiange <= 0.5)
                {
                    color.a = jiange * 2;
                    hongshan.GetComponent<Image>().color = color;
                }
                else
                {
                    color.a = 2 - (jiange * 2);
                    hongshan.GetComponent<Image>().color = color;
                }
            }
            else if (jiange < 3)
            {
                jiange -= 2;
                if (jiange <= 0.5)
                {
                    color.a = jiange * 2;
                    hongshan.GetComponent<Image>().color = color;
                }
                else
                {
                    color.a = 2 - (jiange * 2);
                    hongshan.GetComponent<Image>().color = color;
                }
            }



        }
    }
}
