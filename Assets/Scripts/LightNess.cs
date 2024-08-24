using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class LightNess : MonoBehaviour
{
    public GameObject LightPerfab;
    public GameObject CenterLightPerfab;
    public GameObject Mask;

    public float MaskSpeed;
    public float ImageSpeed;
    List<GameObject> LightList = new List<GameObject>();
    List<Light2D> light2DList = new List<Light2D>();
    float breaktimer;
    new GameObject light;
    GameObject centerlight;
    GameObject mask;
    GameObject canvas;
    Light2D light2d;
    Light2D centerlight2d;
    public int LightNumber;
    public float RotationSpeed;
    int RandomRotation;
    public float IntensitySpeed;
    public float OuterRadiusSpeed;
    public float ScaleSpeed;
    //public float SpriteMaskSpeed;
    int i = 0;
    bool isok = false;

    bool isready = false;
    bool isfinished = false;
    float timer;
    float centertimer;
    float imagetimer;
    void Start()
    {
        /*canvas = GameObject.Find("Canvas");
        Debug.Log(canvas);
        mask = Instantiate(Mask,canvas.transform);*/
        Mask.SetActive(true);
    }
    void Initialization()
    {
        light = GameObject.Instantiate(LightPerfab);
        light.transform.parent = transform;
        light2d = light.GetComponent<Light2D>();
        light.transform.localRotation = Quaternion.Euler(0, 0, RandomRotation);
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
            LightList.Add(light);
            light2DList.Add(light2d);
            breaktimer = 0;
        }
        if (breaktimer >= 0.1 && i < LightNumber)
        {
            RandomRotation = Random.Range(0, 360);
            Initialization();
            i++;
            LightList.Add(light);
            light2DList.Add(light2d);
            breaktimer = 0;
        }
        if (!isfinished)
        {
            float newmaskscale = 2.5f + timer * ImageSpeed;
            Mask.GetComponent<RectTransform>().localScale = new Vector3(newmaskscale, newmaskscale, newmaskscale);
        }

        foreach (GameObject light in LightList)
        {
            timer += Time.deltaTime;

            light.transform.localRotation = Quaternion.Euler(0f, 0f, LightList[LightList.IndexOf(light)].transform.localRotation.eulerAngles.z + RotationSpeed);
            if (light2DList[LightList.IndexOf(light)].intensity <= 15)
            {
                light2DList[LightList.IndexOf(light)].intensity = IntensitySpeed * timer;
                if (LightList[LightList.IndexOf(light)].transform.localScale.y <= 35)
                {
                    light.transform.localScale = new Vector3(30, (float)(20 + ScaleSpeed * timer), 0);
                    Debug.Log(light.transform.localScale);
                }
                else { light.transform.localScale = new Vector3(30, 36f, 0); }
            }
            else
            {
                if (LightList[LightList.IndexOf(light)].transform.localScale.y <= 35)
                {
                    light.transform.localScale = new Vector3(30, (float)(20 + ScaleSpeed * timer) + ScaleSpeed, 0);
                    Debug.Log(light.transform.localScale);
                }
                else
                {
                    light.transform.localScale = new Vector3(30, 36f, 0);
                    light2DList[LightList.IndexOf(light)].intensity = 16;
                    isready = true;
                }

            }
            if (isready)
            {
                if (!isok)
                {
                    Final();
                }
                centertimer += Time.deltaTime;

                centerlight2d.pointLightOuterRadius = 2 + OuterRadiusSpeed * centertimer;
                centerlight2d.pointLightInnerRadius = (float)(0.5 * centerlight2d.pointLightOuterRadius);

                Mask.GetComponent<RectTransform>().sizeDelta = new Vector2(100 - imagetimer * MaskSpeed, 100 - imagetimer * MaskSpeed);
                if (centerlight2d.pointLightOuterRadius >= 10)
                {
                    imagetimer += Time.deltaTime;
                    Mask.GetComponent<Image>().enabled = true;

                }
                if (centerlight2d.pointLightOuterRadius >= 15)
                {
                    isfinished = true;

                }
                if (centerlight2d.pointLightOuterRadius >= 25)
                {

                    GameObject.Destroy(gameObject);
                    Mask.transform.parent.gameObject.SetActive(false);
                }
            }

        }

    }
}
