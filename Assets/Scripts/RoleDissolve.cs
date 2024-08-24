using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoleDissolve : MonoBehaviour
{
    Material dissolve;
    public GroundDissolve grounddissolve;
    //bool isCreate = false;
    bool isInstantiate = false;
    bool isrolechange = false;
    void Start()
    {

    }

    // Update is called once per frame
    public bool isChange()
    {
        dissolve = GetComponent<SpriteRenderer>().material;
        if (grounddissolve.kind != 1)
        {

            dissolve.SetInt("_LR", 1);
            dissolve.SetInt("_UD", 0);
            dissolve.SetInt("_Direction", -100);
            dissolve.SetInt("_DisscoverProcess", grounddissolve.role.NDRight);
        }
        isrolechange = true;
        return isrolechange;
    }

    void Update()
    {
        if (isrolechange)
        {



            switch (grounddissolve.a)
            {
                case 1://最右边地图出现
                    if (!isInstantiate)
                    {

                        dissolve.SetInt("_LR", 1);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", -100);
                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.NDLeft);
                        isInstantiate = true;

                    }

                    dissolve.SetInt("_DisscoverProcess", (int)((grounddissolve.MapProcess * grounddissolve.role.k1) + grounddissolve.role.b1));
                    //Debug.Log("rolek1:" + grounddissolve.role.k1 + "roleb1:" + grounddissolve.role.b1);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_DisscoverProcess"));
                    if (dissolve.GetInt("_DisscoverProcess") >= grounddissolve.role.NDRight)
                    {

                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.NDRight);
                        isInstantiate = false;
                    }

                    break;
                case -2://最右边地图消失

                    if (!isInstantiate)
                    {

                        isInstantiate = true;
                        dissolve.SetInt("_LR", 1);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", -100);
                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.NDRight);

                    }
                    dissolve.SetInt("_DisscoverProcess", (int)((grounddissolve.MapProcess * grounddissolve.role.k1) + grounddissolve.role.b1));
                    //Debug.Log("rolek1:" + grounddissolve.role.k1 + "roleb1:" + grounddissolve.role.b1);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_DisscoverProcess"));
                    if (dissolve.GetInt("_DisscoverProcess") <= grounddissolve.role.NDLeft)
                    {

                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.NDLeft);
                        isInstantiate = false;
                    }
                    break;
                case 2://最左边地图出现
                    if (!isInstantiate)
                    {

                        isInstantiate = true;
                        dissolve.SetInt("_LR", 1);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", 100);
                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.PDRight);

                    }

                    dissolve.SetInt("_DisscoverProcess", (int)((grounddissolve.MapProcess * grounddissolve.role.k3) + grounddissolve.role.b3));
                    //Debug.Log("rolek3:" + grounddissolve.role.k3 + "roleb3:" + grounddissolve.role.b3);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_DisscoverProcess"));
                    if (dissolve.GetInt("_DisscoverProcess") >= grounddissolve.role.PDLeft)
                    {

                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.PDLeft);

                        isInstantiate = false;
                    }

                    break;
                case -1://最左边地图消失
                    if (!isInstantiate)
                    {

                        isInstantiate = true;
                        dissolve.SetInt("_LR", 1);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", 100);
                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.PDLeft);


                    }

                    dissolve.SetInt("_DisscoverProcess", (int)((grounddissolve.MapProcess * grounddissolve.role.k3) + grounddissolve.role.b3));

                    //Debug.Log("rolek3:" + grounddissolve.role.k3 + "roleb3:" + grounddissolve.role.b3);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_DisscoverProcess"));
                    if (dissolve.GetInt("_DisscoverProcess") <= grounddissolve.role.PDRight)
                    {

                        dissolve.SetInt("_DisscoverProcess", grounddissolve.role.PDRight);

                        isInstantiate = false;
                    }

                    break;
                case 3://最下边地图出现

                    if (!isInstantiate)
                    {

                        isInstantiate = true;
                        dissolve.SetInt("_LR", 0);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", 100);
                        dissolve.SetInt("_UDprocess", grounddissolve.role.PDUp);

                    }


                    dissolve.SetInt("_UDprocess", (int)(grounddissolve.MapProcess * grounddissolve.role.k5 + grounddissolve.role.b5));
                    //Debug.Log("rolek5:" + grounddissolve.role.k5 + "roleb5:" + grounddissolve.role.b5);
                   //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_UDprocess"));
                    if (dissolve.GetInt("_UDprocess") >= grounddissolve.role.PDDown)
                    {

                        dissolve.SetInt("_UDprocess", grounddissolve.role.PDDown);
                        isInstantiate = false;
                    }
                    break;
                case -4://最下边地图消失
                    if (!isInstantiate)
                    {

                        isInstantiate = true;

                        dissolve.SetInt("_LR", 0);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", 100);
                        dissolve.SetInt("_UDprocess", grounddissolve.role.PDDown);


                    }

                    dissolve.SetInt("_UDprocess", (int)(grounddissolve.MapProcess * grounddissolve.role.k5 + grounddissolve.role.b5));
                    //Debug.Log("rolek5:" + grounddissolve.role.k5 + "roleb5:" + grounddissolve.role.b5);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_UDprocess"));
                    if (dissolve.GetInt("_UDprocess") <= grounddissolve.role.PDUp)
                    {

                        dissolve.SetInt("_UDprocess", grounddissolve.role.PDUp);
                        isInstantiate = false;

                    }

                    break;
                case 4://最上边地图出现
                    if (!isInstantiate)
                    {

                        dissolve.SetInt("_LR", 0);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", -100);
                        dissolve.SetInt("_UDprocess", grounddissolve.role.NDDown);
                        isInstantiate = true;
                    }

                    dissolve.SetInt("_UDprocess", (int)(grounddissolve.MapProcess * grounddissolve.role.k7 + grounddissolve.role.b7));
                    //Debug.Log("rolek7:" + grounddissolve.role.k7 + "roleb7:" + grounddissolve.role.b7);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_UDprocess"));
                    if (dissolve.GetInt("_UDprocess") >= grounddissolve.role.NDUp)
                    {

                        dissolve.SetInt("_UDprocess", grounddissolve.role.NDUp);
                        isInstantiate = false;
                    }
                    break;
                case -3://最上边地图消失
                    if (!isInstantiate)
                    {

                        dissolve.SetInt("_LR", 0);
                        dissolve.SetInt("_UD", 0);
                        dissolve.SetInt("_Direction", -100);
                        dissolve.SetInt("_UDprocess", grounddissolve.role.NDUp);
                        isInstantiate = true;

                    }
                    dissolve.SetInt("_UDprocess", (int)(grounddissolve.MapProcess * grounddissolve.role.k7 + grounddissolve.role.b7));
                    //Debug.Log("rolek7:" + grounddissolve.role.k7 + "roleb7:" + grounddissolve.role.b7);
                    //Debug.Log("rolemap:" + grounddissolve.MapProcess);
                    //Debug.Log("role:" + dissolve.GetInt("_UDprocess"));
                    if (dissolve.GetInt("_UDprocess") <= grounddissolve.role.NDDown)
                    {

                        dissolve.SetInt("_UDprocess", grounddissolve.role.NDDown);
                        isInstantiate = false;
                    }
                    break;
            }
        }
    }
}

