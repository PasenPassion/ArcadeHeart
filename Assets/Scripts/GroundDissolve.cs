using System.Collections;
using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;

public class GroundDissolve : MonoBehaviour
{
    public float MapDissolveSpeed;
    float time = 0;
    Material groundmaterial;
    MapGround _ground;
    public int a = 0;
    public int kind = 1;
    bool isInstantiate;
    public bool isEnd;
    //public bool isrolechange;
    public float MapProcess;
    public float psSpeed;
    public GameObject ParticleSystemPerfeb;
    GameObject particlesystem;
    ParticleSystem.MainModule mainmodule;
    ParticleSystem.ShapeModule shapemodule;
    public class Ground
    {
        public int PDLeft = 385;
        public int PDRight = -280;
        public int PDUp = -273;
        public int PDDown = 615;
        public int NDRight = 385;
        public int NDLeft = -280;
        public int NDUp = 382;
        public int NDDown = -468;
    }
    public class Role
    {

        public int PDLeft;
        public int PDRight;
        public int PDUp;
        public int PDDown;
        public int NDRight;
        public int NDLeft;
        public int NDUp;
        public int NDDown;
        public float k1;
        public float k3;
        public float k5;
        public float k7;
        public float b1;
        public float b3;
        public float b5;
        public float b7;
        public void Set(int pdLeft, int pdRight, int pdUp, int pdDown, int ndRight, int ndLeft, int ndUp, int ndDown,
            float s1, float c1, float s3, float c3, float s5, float c5, float s7, float c7)
        {
            PDLeft = pdLeft;
            PDRight = pdRight;
            PDUp = pdUp;
            PDDown = pdDown;
            NDRight = ndRight;
            NDLeft = ndLeft;
            NDUp = ndUp;
            NDDown = ndDown;
            k1 = s1;
            k3 = s3;
            k5 = s5;
            k7 = s7;
            b1 = c1;
            b3 = c3;
            b5 = c5;
            b7 = c7;
        }
    }
    public Role role = new Role();
   public Ground ground = new Ground();
   
    void Start()
    {
        _ground = GetComponent<MapGround>();

        //groundmaterial.SetInt("_LR", 1);
        //groundmaterial.SetInt("_UD", 0);
        //groundmaterial.SetInt("_Direction", -100);
        //groundmaterial.SetInt("_DisscoverProcess", ground.NDRight);
    }


    /*void OnDestroy()
    {
        Destroy(groundmaterial);
    }*/
    void Create()
    {
        particlesystem = GameObject.Instantiate(ParticleSystemPerfeb);
        particlesystem.transform.parent = transform;
        mainmodule = particlesystem.GetComponent<ParticleSystem>().main;
        shapemodule = particlesystem.GetComponent<ParticleSystem>().shape;

    }
    void destory()
    {
        particlesystem.GetComponent<ParticleSystem>().Stop();
        Destroy(particlesystem);
    }
    public void isChange()
    {
        groundmaterial = GetComponent<SpriteRenderer>().material;
        groundmaterial.SetInt("_LR", 1);
        groundmaterial.SetInt("_UD", 0);
        groundmaterial.SetInt("_Direction", -100);
        groundmaterial.SetInt("_DisscoverProcess", ground.NDRight);
        switch (kind)
        {
            case 1://ground
                role.Set(385, -280, -273, 615, 385, -280, 382, -468, 1, 0, 1, 0, 1, 0, 1, 0);
                break;
            case 4://destiny
                role.Set(515, -375, -655, 330, 515, -360, 815, -175,
                    1.29f, -2.1f, 1.29f, -0.19f, 1.31f, -6.03f, 1.38f, -4.6f);
                break;
            case 3://player
                role.Set(490, -260, -1200, 350, 415, -335, 1250, -200,
                    1.51f, -2.49f, 1.83f, -1.86f, 1.55f, -16.61f, 1.57f, -3.86f);
                break;
            case 5://daodiaoren
                role.Set(518, -358, -1110, 395, 510, -366, 1260, -240,
                    1.37f, 0.48f, 1.3f, 2.86f, 1.13f, -4.03f, 1.36f, -2.56f);
                break;
            case 6://justice
                role.Set(672, -465, -1335, 555, 690, -448, 1557, -332,
                    2.28f, 1.29f, 2.26f, -5.65f, 2.36f, -11.12f, 2.39f, -6.73f);
                break;
              case 7://Power
                role.Set(710,-485,-1255,535,715,-485,1480,-307,
                    2.27f,0.08f, 2.27f, 0.08f,2.39f,-9.07f,2.38f,-7.21f);
                break;
            case 8://Tower
                role.Set(357, -252, -730, 215, 350, -255, 840, -106,
                    1.01f, 0.95f, 1.01f, 0.95f, 1, 1, 0.96f, 3.48f);
                break;
            case 9://devil
                role.Set(690, -475, -860, 815, 695, -530, 1150, -600,
                    2.05f, 1.77f, 2.05f, 1.77f, 2.18f, 2, 2.19f, -1.86f);
                break;
            case 10://SleepDevil
                role.Set(490,-345,-205,335,490,-345,452,-180,
                    1.14f,0.08f,1.42f,-1.53f,1.48f,-4.35f,1.42f,8.46f);
                break;
            case 11://NeckDevil
                role.Set(340, -200, -915, 260, 305, -235, 1030, -160,
                    1.18f,-5.92f,1.15f,-9.89f,1.26f,-0.54f,1.29f,-2.35f);
                break;
          
        }
    }
    void Update()
    {
        switch (a)
        {
            case 1://从左向右出现
                if (!isInstantiate)
                {
                    groundmaterial.SetInt("_LR", 1);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", -100);
                    groundmaterial.SetInt("_DisscoverProcess", role.NDLeft);
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x - 3f, transform.position.y + 0.18f, transform.position.z);
                    mainmodule.startSpeed = 0.5f;//0.5
                    shapemodule.rotation = new Vector3(0, 0, -90);
                    //shapemodule.scale = new Vector3(0.7f, 1, 1);
                    isInstantiate = true;
                }
                time += Time.deltaTime;

                particlesystem.transform.position = new Vector3(psSpeed * time, transform.position.y + 0.18f, transform.position.z);
                MapProcess = role.NDLeft + MapDissolveSpeed * time;
                groundmaterial.SetInt("_DisscoverProcess", (int)(MapProcess));
                groundmaterial.SetInt("_DisscoverProcess", (int)(MapProcess));

                if (groundmaterial.GetInt("_DisscoverProcess") >= ground.NDRight)
                {
                    End();
                    groundmaterial.SetInt("_DisscoverProcess", ground.NDRight);
                    //Destroy(groundmaterial);
                }

                break;
            case -2://从右向左消失
                if (!isInstantiate)
                {
                    groundmaterial.SetInt("_LR", 1);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", -100);
                    groundmaterial.SetInt("_DisscoverProcess", ground.NDRight);
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x - 3f, transform.position.y + 0.18f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, -90);
                    //shapemodule.scale = new Vector3(0.7f, 1, 1);
                    mainmodule.startSpeed = -0.5f;//-0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(-psSpeed * time, transform.position.y - 0.18f, transform.position.z);
                MapProcess = role.NDRight - MapDissolveSpeed * time;
                groundmaterial.SetInt("_DisscoverProcess", (int)(MapProcess));
                if (groundmaterial.GetInt("_DisscoverProcess") <= ground.NDLeft)
                {
                    End();
                    groundmaterial.SetInt("_DisscoverProcess", ground.NDLeft);
                    //Destroy(groundmaterial);
                }

                break;
            case 2://从右向左出现
                if (!isInstantiate)
                {

                    groundmaterial.SetInt("_LR", 1);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", 100);
                    groundmaterial.SetInt("_DisscoverProcess", ground.PDRight);
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x + 3f, transform.position.y - 0.18f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, -90);
                    //shapemodule.scale = new Vector3(0.7f, 1, 1);
                    mainmodule.startSpeed = -0.5f;//-0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(-psSpeed * time, transform.position.y - 0.18f, transform.position.z);
                MapProcess = role.PDRight + MapDissolveSpeed * time;
                groundmaterial.SetInt("_DisscoverProcess", (int)(MapProcess));
                if (groundmaterial.GetInt("_DisscoverProcess") >= ground.PDLeft)
                {
                    End();
                    groundmaterial.SetInt("_DisscoverProcess", ground.PDLeft);
                    //Destroy(groundmaterial);
                }

                break;
            case -1://从左向右消失
                if (!isInstantiate)
                {

                    groundmaterial.SetInt("_LR", 1);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", 100);
                    groundmaterial.SetInt("_DisscoverProcess", ground.PDLeft);
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x - 3f, transform.position.y - 0.18f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, -90);
                    // shapemodule.scale = new Vector3(0.7f, 1, 1);
                    mainmodule.startSpeed = -0.5f;//-0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(psSpeed * time, transform.position.y - 0.18f, transform.position.z);
                MapProcess = role.PDLeft - MapDissolveSpeed * time;
                groundmaterial.SetInt("_DisscoverProcess", (int)(MapProcess));
                if (groundmaterial.GetInt("_DisscoverProcess") <= ground.PDRight)
                {
                    End();
                    groundmaterial.SetInt("_DisscoverProcess", ground.PDRight);
                    //Destroy(groundmaterial);
                }

                break;
            case 3://从上到下出现
                if (!isInstantiate)
                {
                    groundmaterial.SetInt("_LR", 0);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", 100);

                    groundmaterial.SetInt("_UDprocess", (int)((role.PDUp - role.b5) / role.k5));


                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x, transform.position.y + 3f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, 0);
                    //shapemodule.scale = new Vector3(0.6f, 1, 1);
                    mainmodule.startSpeed = -0.5f;//-0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(transform.position.x, -psSpeed * time, transform.position.z);

                MapProcess = (role.PDUp - role.b5) / role.k5 + MapDissolveSpeed * time;
                groundmaterial.SetInt("_UDprocess", (int)(MapProcess));
                if (groundmaterial.GetInt("_UDprocess") >= ground.PDDown)//终点都是地图最下边界
                {
                    End();
                    groundmaterial.SetInt("_UDprocess", ground.PDDown);
                    //Destroy(groundmaterial);
                }

                break;
            case -4://从下到上消失
                if (!isInstantiate)
                {

                    groundmaterial.SetInt("_LR", 0);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", 100);
                    groundmaterial.SetInt("_UDprocess", ground.PDDown);//起点都是从地图最下边界开始
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x, transform.position.y - 5f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, 0);
                    //shapemodule.scale = new Vector3(0.6f, 1, 1);
                    mainmodule.startSpeed = -0.5f;//-0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(transform.position.x, psSpeed * time, transform.position.z);
                MapProcess = ground.PDDown - MapDissolveSpeed * time;
                groundmaterial.SetInt("_UDprocess", (int)(MapProcess));
                if (groundmaterial.GetInt("_UDprocess") <= (int)((role.PDUp - role.b5) / role.k5 - 20))
                {
                    End();
                    groundmaterial.SetInt("_UDprocess", role.PDUp);
                    //Destroy(groundmaterial);
                }

                break;
            case 4://从下到上出现
                if (!isInstantiate)
                {
                    groundmaterial.SetInt("_LR", 0);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", -100);
                    groundmaterial.SetInt("_UDprocess", ground.NDDown);
                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x, transform.position.y - 5f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, 0);
                    //shapemodule.scale = new Vector3(0.6f, 1, 1);
                    mainmodule.startSpeed = 0.5f;//0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;
                particlesystem.transform.position = new Vector3(transform.position.x, psSpeed * time, transform.position.z);
                MapProcess = ground.NDDown + MapDissolveSpeed * time;
                groundmaterial.SetInt("_UDprocess", (int)(MapProcess));
                if (groundmaterial.GetInt("_UDprocess") >= (int)((role.NDUp - role.b7) / role.k7 + 20))
                {
                    End();
                    groundmaterial.SetInt("_UDprocess", role.NDUp);
                    //Destroy(groundmaterial);
                }

                break;

            case -3://从上到下消失
                if (!isInstantiate)
                {
                    groundmaterial.SetInt("_LR", 0);
                    groundmaterial.SetInt("_UD", 0);
                    groundmaterial.SetInt("_Direction", -100);

                    groundmaterial.SetInt("_UDprocess", (int)((role.NDUp - role.b7) / role.k7));

                    Create();
                    particlesystem.transform.position = new Vector3(transform.position.x, transform.position.y + 3f, transform.position.z);
                    shapemodule.rotation = new Vector3(0, 0, 0);
                    //shapemodule.scale = new Vector3(06f, 1, 1);
                    mainmodule.startSpeed = 0.5f;//0.5
                    isInstantiate = true;
                }
                time += Time.deltaTime;

                MapProcess = (int)((role.NDUp - role.b7) / role.k7 - MapDissolveSpeed * time);
                groundmaterial.SetInt("_UDprocess", (int)(MapProcess));
                particlesystem.transform.position = new Vector3(transform.position.x, -psSpeed * time, transform.position.z);
                if (groundmaterial.GetInt("_UDprocess") <= ground.NDDown)
                {
                    End();
                    groundmaterial.SetInt("_UDprocess", ground.NDDown);
                    //Destroy(groundmaterial);
                }

                break;

        }
    }
    void End()
    {
        isEnd = true; 
        destory(); 
        _ground.RecoverMaterial();
        a = 0;
        time = 0;
        isInstantiate = false;
    }
}
