using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class LightEffect : MonoBehaviour
{
    public GameObject LightPerfab;
    public GameObject CenterLightPerfab;
    List<GameObject> LightList = new List<GameObject>();
    List<Light2D> light2DList = new List<Light2D>();
    float breaktimer;
    GameObject _light;
    GameObject centerlight;
    Light2D light2d;
    Light2D centerlight2d;
    public int LightNumber;
    public float RotationSpeed;
    int RandomRotation;
    public float IntensitySpeed;
    public float OuterRadiusSpeed;
    public float ScaleSpeed;
    int i = 0;
    bool isok=false;
    bool isready = false;
    float timer;
    float centertimer;
    void Start()
    {
       
    }
void Initialization()
    {
        _light = GameObject.Instantiate(LightPerfab);
        _light.transform.parent = transform;
        light2d = _light.GetComponent<Light2D>();
        _light.transform.localRotation= Quaternion.Euler(0, 0,RandomRotation);
    }
    void Final()
    {
        centerlight = GameObject.Instantiate(CenterLightPerfab);
        centerlight.transform.parent = transform;
        centerlight2d = centerlight.GetComponent<Light2D>();
        isok = true;
    }

    void Update()
    {
    
        breaktimer += Time.deltaTime;
        if (i == 0)
        {
            RandomRotation = Random.Range(0, 360);
            Initialization();
            i++;
            LightList.Add(_light);
            light2DList.Add(light2d);
            breaktimer = 0;
        }
        if (breaktimer>=0.1&&i<LightNumber) {
            RandomRotation = Random.Range(0, 360);
            Initialization();
            i++;
            LightList.Add(_light);
            light2DList.Add(light2d);
            breaktimer = 0;
        }

        foreach (GameObject _light in LightList)
        {
            timer += Time.deltaTime;
            //var q = new Quaternion();
            _light.transform.localRotation = Quaternion.Euler(0f, 0f, LightList[LightList.IndexOf(_light)].transform.localRotation.eulerAngles.z + RotationSpeed);
            if (light2DList[LightList.IndexOf(_light)].intensity <= 15)
            {
                light2DList[LightList.IndexOf(_light)].intensity = IntensitySpeed * timer;
                if (LightList[LightList.IndexOf(_light)].transform.localScale.y <= 1)
                {
                    _light.transform.localScale = new Vector3(1, (float)(0.5 +ScaleSpeed*timer), 1);
                }
                else { _light.transform.localScale = new Vector3(1, 1, 1); }
            }
            else
            {
                if (LightList[LightList.IndexOf(_light)].transform.localScale.y <= 1)
                {
                    _light.transform.localScale = new Vector3(1, (float)(0.5 + ScaleSpeed * timer) + ScaleSpeed, 1);
                }
                else { _light.transform.localScale = new Vector3(1, 1, 1); }
                light2DList[LightList.IndexOf(_light)].intensity = 15;
                isready = true;
            }
            if (isready)
            {
                if (!isok)
                {
                    Final();
                }
                centertimer += Time.deltaTime;
                
                    centerlight2d.pointLightOuterRadius =2+ OuterRadiusSpeed*centertimer;
                centerlight2d.pointLightInnerRadius = (float)(0.5 * centerlight2d.pointLightOuterRadius);
                if (centerlight2d.pointLightOuterRadius >= 35)
                {
                    GameObject.Destroy(gameObject);

                }
            }

        }
       
    }
}
