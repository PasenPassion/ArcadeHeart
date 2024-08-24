using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
enum CardState
{
    Cooling,
    WaitingSun,
    Ready
}
public class Card : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public int a;
    private CardState cardstate = CardState.WaitingSun;
    public GameObject CardLight;
    public GameObject CardBlack;
    public GameObject highlight;
    public GameObject explaination;
    public GameObject explainimage;
    public Image CardMask;
    [SerializeField]
    private float cdTime = 2;
    private float cdTimer = 0;
    //private float scTimer = 0;//暂时使用生成阳光
    public int needSunpoint = 50;//需要知道当前植物种类，从而获取其需要阳光值
    public int haveSunpoint;
    private Image yixing;//异形buttom
    private Vector3 yuanwei;
    private void Start()
    {
        yuanwei = gameObject.transform.position;
        //yixing = transform.GetComponent<Image>();
        //yixing.alphaHitTestMinimumThreshold = 0.1f;
    }
    private void Update()
    {
        haveSunpoint = GameObject.Find("GameStart").gameObject.GetComponent<GameStart>().money;
        //scTimer += Time.deltaTime;
        //if (scTimer >= 1)
        //{
        //    haveSunpoint += 5;
        //    scTimer = 0;
        //}
        switch (cardstate)
        {
            case CardState.Cooling:
                CoolingUpdate();
                break;
            case CardState.WaitingSun:
                WaitingSunUpdate();
                break;
            case CardState.Ready:
                ReadyUpdate();
                break;
            default:
                break;
        }
    }
    void CoolingUpdate()
    {
        cdTimer += Time.deltaTime;
        float v = (cdTime - cdTimer) / cdTime;
        CardMask.fillAmount = v;
        //Debug.Log(v);
        if (cdTimer >= cdTime)
        {
            TransitionToWaitingSun();
        }
    }
    void WaitingSunUpdate()
    {
        this.GetComponent<Button>().interactable = false;
        if (needSunpoint <= haveSunpoint)
        {
            TransitionToReady();
        }
    }
    void ReadyUpdate()
    {
        if (needSunpoint > haveSunpoint)
        {
            TransitionToWaitingSun();
        }
    }
    void TransitionToWaitingSun()
    {
        cardstate = CardState.WaitingSun;
        CardLight.SetActive(false);
        CardBlack.SetActive(true);
        CardMask.gameObject.SetActive(false);
    }
    void TransitionToReady()
    {
        this.GetComponent<Button>().interactable = true;
        cardstate = CardState.Ready;
        CardLight.SetActive(true);
        CardBlack.SetActive(false);
        CardMask.gameObject.SetActive(false);
    }
    void TransitionToCooling()
    {
        this.GetComponent<Button>().interactable = false;
        cdTimer = 0;
        cardstate = CardState.Cooling;
        //haveSunpoint -= needSunpoint;
        CardLight.SetActive(false);
        CardBlack.SetActive(true);
        CardMask.gameObject.SetActive(true);
    }
    public void OnClick()
    {
        if (needSunpoint > haveSunpoint)
        {
            return;
        }
        TransitionToCooling();

    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        gameObject.transform.position = new Vector3(transform.position.x-0.1f,transform.position.y+0.2f,transform.position.z);
        gameObject.transform.localScale = new Vector3(1.2f,1.2f,1.2f);
        highlight.SetActive(true);
        a = 1;
        explaination.SetActive(true);
        explainimage.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        gameObject.transform.position = yuanwei;
        gameObject.transform.localScale = new Vector3(1,1,1);
        highlight.SetActive(false);
        explaination.SetActive(false);
        explainimage.SetActive(false);
    }
    
}
