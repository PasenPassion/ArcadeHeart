using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using EasyTransition;

public class fourbutton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject black;
    public GameObject white;
    public GameObject panel;
    public GameObject buttons;
    // Start is called before the first frame update
    void Start()
    {
        //AudioManager.Instance.PlayMusic("startBgm");
        black.SetActive(true);
        white.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        black.SetActive(false);
        white.SetActive(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        black.SetActive(true);
        white.SetActive(false);
    }
    public void diyiguan()
    {
        AudioManager.Instance.PlaySfx("icon");
        TransitionManager.Instance.LoadScene("1", "RectangleGrid", 0);
    }
    public void ccontinue()
    {
        AudioManager.Instance.PlaySfx("icon");
        if (PlayerPrefs.HasKey("MaxLevel"))
            TransitionManager.Instance.LoadScene(PlayerPrefs.GetInt("MaxLevel") + 1, "RectangleGrid", 0);
        else
            TransitionManager.Instance.LoadScene(2, "RectangleGrid", 0);
    }
    public void maker()
    {
        setting();
        buttons.SetActive(false);
    }
    public void closeMaker()
    {
        closeSetting();
        buttons.SetActive(true);
    }
    public void setting()
    {
        AudioManager.Instance.PlaySfx("icon");
        panel.SetActive(true);
    }
    public void closeSetting()
    {
        AudioManager.Instance.PlaySfx("icon");
        panel.SetActive(false);
        black.SetActive(true);
        white.SetActive(false);
    }

}

