using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using EasyTransition;

public class logo : MonoBehaviour
{
    public void startt()
    {
        TransitionManager.Instance.LoadScene(1,"Fade",0);
        
    }
}
