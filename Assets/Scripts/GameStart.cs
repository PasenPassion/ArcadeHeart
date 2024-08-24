using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using EasyTransition;
//[System.Serializable]
public class Map
{
    public int row;
    public int col;
    public int[,] data;
    public bool[,] haveSun;
    public Map(TextAsset maptxt)
    {
        string[] lines = maptxt.text.Split('\n');
        row = lines.Length;
        col = lines[0].Length - 1;
        data = new int[row, col];
        haveSun = new bool[row, col];
        Generate(maptxt);
    }
    //生成地图
    void Generate(TextAsset maptxt)
    {
        string[] lines = maptxt.text.Split('\n');
        //从txt文件中读入
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                data[i, j] = lines[i][j] - '0';
            }
        }

    }
    //针对角色获取空地
    public List<Vector2Int> GetEmptyGround()
    {
        List<Vector2Int> EmptyGround = new();
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                if (data[i, j] == 1)
                {
                    EmptyGround.Add(new Vector2Int(i, j));
                }
            }
        }
        return EmptyGround;
    }
    public Vector2Int GenerateNew(int type)
    {
        //随机选择一块空地生成
        var EmptyGround = GetEmptyGround();
        if (type == 2)
        {
            //意识不生成在玩家旁边
            List<Vector2Int> playerSides = GetFourNearSides(GetPlayer());
            foreach (var side in playerSides)
            {
                if (EmptyGround.Contains(side))
                {
                    EmptyGround.Remove(side);
                }
            }
        }
        if (EmptyGround.Count > 0)
        {
            int num = UnityEngine.Random.Range(0, EmptyGround.Count);
            Vector2Int pos = EmptyGround[num];
            data[pos[0], pos[1]] = type;
            return pos;
        }
        else
            return new Vector2Int(-1, -1);
    }
    public Vector2Int GenerateSun()
    {
        //随机选择一块空地生成
        List<Vector2Int> EmptyGround = new();
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                if (data[i, j] != 0 && !haveSun[i, j])
                {
                    EmptyGround.Add(new Vector2Int(i, j));
                }
            }
        }
        if (EmptyGround.Count > 0)
        {
            int num = UnityEngine.Random.Range(0, EmptyGround.Count);
            Vector2Int pos = EmptyGround[num];
            haveSun[pos[0], pos[1]] = true;
            return pos;
        }
        else
            return new Vector2Int(-1, -1);
    }
    //获取同方向的相邻格子
    public List<Vector2Int> GetNeighbours(Vector2Int point, bool isVertical)
    {
        List<Vector2Int> neighbors = new List<Vector2Int>();
        //获取周围的格子
        //横向变换
        if (!isVertical)
        {
            for (int i = 1; i < col; i++)
            {
                if (!IsValidGrid(new Vector2Int(point.x, point.y + i)))
                    break;

                if (IsValidGrid(new Vector2Int(point.x, point.y + i)))
                {
                    neighbors.Add(new Vector2Int(point.x, point.y + i));
                }
            }
            for (int i = 1; i < col; i++)
            {
                if (!IsValidGrid(new Vector2Int(point.x, point.y - i)))
                    break;

                if (IsValidGrid(new Vector2Int(point.x, point.y - i)))
                {
                    neighbors.Add(new Vector2Int(point.x, point.y - i));
                }
            }

        }
        else
        {
            //纵向变换
            for (int i = 1; i < row; i++)
            {
                if (!IsValidGrid(new Vector2Int(point.x + i, point.y)))
                    break;
                if (IsValidGrid(new Vector2Int(point.x + i, point.y)))
                {
                    neighbors.Add(new Vector2Int(point.x + i, point.y));
                }

            }
            for (int i = 1; i < row; i++)
            {
                if (!IsValidGrid(new Vector2Int(point.x - i, point.y)))
                    break;
                if (IsValidGrid(new Vector2Int(point.x - i, point.y)))
                {
                    neighbors.Add(new Vector2Int(point.x - i, point.y));
                }

            }

        }

        return neighbors;
    }
    #region 获取边界（暂时没用）
    //public List<Vector2Int> GetBoundary(Vector2Int point)
    //{
    //    List<Vector2Int> boundary = new List<Vector2Int>();
    //    //获取周围的格子
    //    if (!IsValidGrid(new Vector2Int(point.x, point.y + 1)))
    //    {
    //        boundary.Add(new Vector2Int(point.x, point.y + 1));
    //    }

    //    if (!IsValidGrid(new Vector2Int(point.x, point.y - 1)))
    //    {
    //        boundary.Add(new Vector2Int(point.x, point.y - 1));
    //    }

    //    if (!IsValidGrid(new Vector2Int(point.x + 1, point.y)))
    //    {
    //        boundary.Add(new Vector2Int(point.x + 1, point.y));
    //    }

    //    if (!IsValidGrid(new Vector2Int(point.x - 1, point.y)))
    //    {
    //        boundary.Add(new Vector2Int(point.x - 1, point.y));
    //    }

    //    return boundary;
    //}
    #endregion
    bool IsValidGrid(Vector2Int point)
    {
        //判断是否为有效地块
        if (point.x >= 0 && point.x < row && point.y >= 0 && point.y < col)
        {
            //bool isVisited = false;
            //for(int i = 0; i < GetNeighbors(point).Count; i++)
            //{
            //    if(IsValidGrid(GetNeighbors(point)[i]))
            //        isVisited = true;
            //}
            //if(!isVisited)
            //    return false;
            //else
            if (data[point.x, point.y] != 0)
                return true;
            else
                return false;
        }
        else
        {
            return false;
        }
    }
    public Vector2Int GetPlayer()
    {
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < col; j++)
            {
                if (data[i, j] == 3)
                    return new Vector2Int(i, j);
            }
        }
        return Vector2Int.zero;
    }
    //获取四边相邻格子
    public List<Vector2Int> GetFourNearSides(Vector2Int point)
    {
        List<Vector2Int> sides = new List<Vector2Int>();
        if (IsValidGrid(new Vector2Int(point.x, point.y + 1)))
        {
            sides.Add(new Vector2Int(point.x, point.y + 1));
        }

        if (IsValidGrid(new Vector2Int(point.x, point.y - 1)))
        {
            sides.Add(new Vector2Int(point.x, point.y - 1));
        }

        if (IsValidGrid(new Vector2Int(point.x + 1, point.y)))
        {
            sides.Add(new Vector2Int(point.x + 1, point.y));
        }

        if (IsValidGrid(new Vector2Int(point.x - 1, point.y)))
        {
            sides.Add(new Vector2Int(point.x - 1, point.y));
        }
        return sides;
    }
    //获取四边不相邻格子
    public List<Vector2Int> GetFourNotNearSides(Vector2Int point)
    {
        List<Vector2Int> sides = new List<Vector2Int>();

        if (IsValidGrid(new Vector2Int(point.x + 1, point.y + 1)))
        {
            sides.Add(new Vector2Int(point.x + 1, point.y + 1));
        }

        if (IsValidGrid(new Vector2Int(point.x - 1, point.y - 1)))
        {
            sides.Add(new Vector2Int(point.x - 1, point.y - 1));
        }

        if (IsValidGrid(new Vector2Int(point.x + 1, point.y - 1)))
        {
            sides.Add(new Vector2Int(point.x + 1, point.y - 1));
        }

        if (IsValidGrid(new Vector2Int(point.x - 1, point.y + 1)))
        {
            sides.Add(new Vector2Int(point.x - 1, point.y + 1));
        }
        return sides;
    }
    //获取周围全体格子
    public List<Vector2Int> GetEightSides(Vector2Int point)
    {
        List<Vector2Int> sides = GetFourNearSides(point);
        sides.AddRange(GetFourNotNearSides(point));
        return sides;
    }
}
[System.Serializable]
public class MapObject
{
    //每格的物体放在一个List里
    public List<GameObject>[,] objects;
    public List<GameObject> attackers;
    public List<GameObject> friendSides;
    public List<GameObject> enemySides;
    //public GameObject mapRoot;
    public MapObject(Map map)
    {
        //mapRoot = MapRoot;
        objects = new List<GameObject>[map.row, map.col];
        attackers = new List<GameObject>();
        friendSides = new List<GameObject>();
        enemySides = new List<GameObject>();
    }

}
public class Opponent
{
    public Vector2Int pos;
    public GameObject obj;
    public Opponent(Vector2Int pos, GameObject obj)
    {
        this.pos = pos;
        this.obj = obj;
    }
}

public class GameStart : MonoBehaviour
{
    enum role
    {
        Empty,
        Ground,//凑数用的
        Aware,
        Player,
        Destiny,
        DaoDiaoRen,
        Justice,
        Power,
        Tower,
        Devil,
        SleepDevil,
        NeckDevil
    };

    List<int> attackers = new List<int>() { 6, 7, 8, 9, 10, 11 };
    List<int> friendSides = new List<int>() { 3, 4, 5, 6, 7, 8 };
    List<int> enemySides = new List<int>() { 9, 10, 11 };
    List<int> improveable = new List<int>() { 4, 6, 7, 8 };
    List<int> haveGenerateComic = new List<int>() { 2, 3, 9 };
    List<int> haveDeathComic = new List<int>() { 3, 9 };
    List<int> haveMoveEffect = new List<int>() { 1, 3, 4, 5, 6, 7, 8, 9, 10, 11 };

    public int level;
    public int startMoney;
    public float interval;
    public Map map;
    public MapObject mapObject;
    //存放地图根节点(遮罩)
    public GameObject mapRoot;
    [Header("(0,0)坐标点")]
    public Transform startPoint;
    [Header("货币槽坐标")]
    public Transform moneyGrid;
    [Header("货币数")]
    public Transform moneyText;
    //[Header("行动点数")]
    //public Transform actPointText;
    [Header("结算")]
    public Transform LoseImage;
    public Transform WinImage;
    [Header("计时")]
    public Transform TimerText;
    [Header("下一关按钮")]
    public Transform LoseNextLevelButton;
    public Transform WinNextLevelButton;
    [Header("高亮框")]
    public GameObject EmphasizeGrid;

    [Header("行动点")]
    public int actTimes;
    int actTimesTop;
    [Header("货币数量")]
    public int money;
    [Header("已收集意识数量")]
    public int aware;
    [Header("需收集意识数量")]
    public int neededAware;
    [Header("每t秒进行一波攻击，生成一个敌人")]
    public float tAttack;
    public float timerAttack;
    [Header("每t秒增加一次行动点数")]
    public float tAddAct;
    float timerAddAct;
    [Header("每t秒增加一个阳光")]
    public float tAddSun;
    float timerAddSun;
    public bool isDrag;
    [Header("地块移动几秒完成")]
    public float duration;
    //public float offset;
    public GameObject xinshoukuang;//新手引导框
    public Text textt;//新手引导文字
    public int xinshoui = 10;//做新手引导用
    public float eighttimer;
    public GameObject lightNew;//新卡牌
    public bool isPlaying;
    public bool gameOver;
    public bool isAttack;
    private GameObject[] coins;
    public GameObject setting;
    bool isAutoMove;
    bool isMove;
    bool[,] improved;
    List<MonoBehaviour> improvedObjs;
    public Material defaultMaterial;
    int GenerateEnemyNum;
    bool haveMenu = true;
    // Start is called before the first frame update
    void Start()
    {
        AudioManager.Instance.PlayMusic("bgm");
        AudioManager.Instance.musicSource.loop = true;
        actTimesTop = 5;
        improvedObjs = new List<MonoBehaviour>();
        map = new Map(Resources.Load<TextAsset>("map/" + level.ToString()));
        mapObject = new MapObject(map);
        Generate();
        improved = new bool[map.row, map.col];

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (haveMenu)
            {
                if (!setting.activeSelf)
                {
                    setting.SetActive(true);
                    isPlaying = false;
                }
                else
                {
                    setting.SetActive(false);
                    isPlaying = true;
                }
            }

        }
        string moneyStr = money.ToString();
        string moneytext = "";
        for (int i = 0; i < moneyStr.Length; i++)
        {
            moneytext += "<sprite=" + moneyStr[i] + ">";
        }
        moneyText.GetComponent<TextMeshProUGUI>().text = moneytext;

        string TimerStr = (10 - timerAttack).ToString("f1");
        if (TimerStr.Length == 4)
        {
            TimerText.GetComponent<TextMeshProUGUI>().text = "<sprite=" + TimerStr[0] + ">" + "<sprite=" + TimerStr[1] + ">" + " " + "<sprite=" + TimerStr[3] + ">" + "<sprite=10>";
            TimerText.transform.Find("point").gameObject.SetActive(false);
            TimerText.transform.Find("point_1").gameObject.SetActive(true);

        }
        else
        {
            TimerText.GetComponent<TextMeshProUGUI>().text = "<sprite=" + TimerStr[0] + ">" + " " + "<sprite=" + TimerStr[2] + ">" + "<sprite=10>";
            TimerText.transform.Find("point_1").gameObject.SetActive(false);
            TimerText.transform.Find("point").gameObject.SetActive(true);
        }
        //moneyText.GetComponent<TextMeshProUGUI>().text = "money:" + money.ToString();
        //actPointText.GetComponent<TextMeshProUGUI>().text = "actPoint:" + actTimes.ToString();

        if (aware >= neededAware && isPlaying && !xinshoukuang.activeSelf)
        {
            isPlaying = false;
            gameOver = true;
            AudioManager.Instance.PlayMusic("end");
            AudioManager.Instance.musicSource.loop = false;
            GameObject attack = Resources.Load<GameObject>("Prefabs/Attack");
            var pos = map.GetPlayer();
            attack = Instantiate(attack, new Vector3(pos.y * interval, -pos.x * interval, 0) + startPoint.position, Quaternion.identity);
            attack.GetComponent<Animator>().SetBool("isWin", true);

            var sequence = DOTween.Sequence();
            //攻击波播放时长
            sequence.SetDelay(2f);
            if (level == 1 || level == 2 || level == 4 || level == 6)
            {
                haveMenu = false;
                sequence.InsertCallback(2f, () =>
                {
                    lightNew.SetActive(true);
                    AudioManager.Instance.PlaySfx("newCard");
                });
                //sequence.Append(lightNew.transform.DOScale(new Vector2(0.36f, 0.36f), 2)).Join(lightNew.transform.DOMove(new Vector2(0, 1), 2));
                //GameObject light = Resources.Load<GameObject>("Prefabs/Lighter");
                //lightNew.transform.DOMoveX(0f, 2);
                //lightNew.transform.DOMoveY(1f, 2);
                //卡牌特效播放时长
                sequence.AppendInterval(2.5f);
            }
            sequence.OnComplete(() =>
            {
                //lightNew.SetActive(false);
                mapRoot.SetActive(false);
                WinImage.gameObject.SetActive(true);
                WinNextLevelButton.gameObject.SetActive(true);
            });

        }
        #region 新手教程
        if (level == 1)
        {

            if (xinshoui > 8)
            {
                coins = GameObject.FindGameObjectsWithTag("Sun");
                for (int i = 0; i < coins.Length; i++)
                {
                    coins[i].GetComponent<CircleCollider2D>().enabled = false;
                }

            }
            neededAware = 1;
            if (timerAddAct > 0 && xinshoui == 10)
            {
                xinshoukuang.SetActive(true);
                textt.text = "拖动地块\n将小男孩移动到正中央";
                xinshoui = 9;

            }
            Vector2 plpos = map.GetPlayer();
            //Debug.Log(plpos);
            Vector2 twothree = new Vector2(2, 3);
            if (plpos == twothree && xinshoui == 9)
            {
                textt.text = "干得漂亮！";
                xinshoui = 8;
            }
            if (xinshoui == 8)
            {

                eighttimer += Time.deltaTime;
                if (eighttimer > 1)
                {
                    for (int i = 0; i < coins.Length; i++)
                    {
                        coins[i].GetComponent<CircleCollider2D>().enabled = true;
                    }
                    textt.text = "点击银币收集";
                    xinshoui = 7;
                }
            }
            if (money >= 25 && xinshoui == 7)
            {
                textt.text = "继续收集银币\n你需要银币来召唤更多棋子";
                xinshoui = 6;
                tAddSun = 5;
            }
            if (money >= 150 && xinshoui == 6)
            {
                textt.text = "将鼠标放置于下方卡牌上\n于左上方弹窗查看棋子效果";
                xinshoui = 5;
            }
            if (xinshoui == 5)
            {
                int a = GameObject.Find("倒吊button").gameObject.GetComponent<Card>().a;
                if (a == 1)
                {
                    textt.text = "点击卡牌召唤棋子";
                    xinshoui = 4;
                }
            }
            if (xinshoui == 4)
            {
                foreach (var x in mapObject.friendSides)
                {
                    if (x.tag == "DaoDiaoRen")
                    {

                        x.GetComponent<DaoDiaoRen>().tGenerate = 10;
                        textt.text = "干得漂亮！";
                        xinshoui = 3;
                        break;
                    }
                }
            }
            if (xinshoui == 3)
            {
                for (int i = 0; i < map.row; i++)
                    for (int j = 0; j < map.col; j++)
                    {
                        if (map.data[i, j] == 2)
                        {
                            isPlaying = false;
                            var pos = GameObject.FindGameObjectWithTag("Aware").transform.position;
                            if (pos != null)
                                EmphasizeGrid.transform.position = pos;
                            EmphasizeGrid.SetActive(true);
                            textt.text = "快看，意识出现了！";
                            xinshoui = 2;
                            break;
                        }
                    }
            }
            if (xinshoui == 2)
            {
                var _aware = GameObject.FindGameObjectWithTag("Aware");
                Vector3 pos = Vector3.zero;
                if (_aware != null)
                {
                    pos = _aware.transform.position;
                    EmphasizeGrid.transform.position = pos;
                    eighttimer += Time.deltaTime;
                    if (eighttimer > 3f)
                    {
                        isPlaying = true;
                        if (EmphasizeGrid != null)
                        {
                            EmphasizeGrid.SetActive(false);
                        }
                        textt.text = "移动地块使小男孩与意识相邻\n小男孩吸收意识，你将取得胜利";
                    }

                }
                else
                {
                    //被吸收了
                    isPlaying = true;
                    eighttimer += Time.deltaTime;
                    if (EmphasizeGrid != null)
                    {
                        EmphasizeGrid.SetActive(false);
                    }
                    textt.text = "移动地块使小男孩与意识相邻\n小男孩吸收意识，你将取得胜利";
                }
                if (aware == 1)
                {
                    xinshoui--;
                    eighttimer = 0;
                    EmphasizeGrid.SetActive(true);
                    isPlaying = false;
                    EmphasizeGrid.transform.position = GameObject.Find("UIAware").transform.GetChild(0).position;
                }
            }
            //if (xinshoui == 1)
            //{
            //    eighttimer += Time.deltaTime;
            //    if (eighttimer > 2f)
            //    {
            //        textt.text = "";
            //        xinshoui--;
            //    }

            //}
            if (xinshoui == 1 && aware == 1)
            {
                eighttimer += Time.deltaTime;
                if (eighttimer > 2f)
                {
                    xinshoui--;
                    EmphasizeGrid.SetActive(false);
                    isPlaying = true;
                    textt.text = "  ";
                    xinshoukuang.SetActive(false);
                }
            }


        }
        if (level == 2)
        {
            tAddSun = 5;
            if (xinshoui < 5)
                eighttimer += Time.deltaTime;
            if (isPlaying && xinshoui == 5)
            {
                isPlaying = false;
                xinshoukuang.SetActive(true);
                EmphasizeGrid.SetActive(true);
                textt.text = "每移动一次地块，会消耗一点能量";
                xinshoui--;
            }
            if (xinshoui == 4 && eighttimer >= 3)
            {
                textt.text = "倒计时结束将会恢复一定能量\n召唤棋子也可获得能量";
                xinshoui--;
            }
            if (xinshoui == 3 && eighttimer >= 6f)
            {
                xinshoukuang.SetActive(false);
                EmphasizeGrid.SetActive(false);
                isPlaying = true;
                xinshoui--;
            }
            if (xinshoui == 2 && mapObject.enemySides.Count > 0)
            {
                xinshoukuang.SetActive(true);
                textt.text = "每次时间耗尽，会有恶魔出现";
                eighttimer = 0;
                xinshoui--;
            }
            if (xinshoui < 2)
            {
                if (eighttimer >= 2)
                {
                    textt.text = "恶魔在时间耗尽之时，对棋子发动攻击";
                }
                if (eighttimer >= 5)
                {
                    textt.text = "保护好小男孩，别让他受到伤害\n一旦小男孩被吞噬，游戏立刻结束！";
                }
                if (eighttimer >= 8)
                {
                    textt.text = " ";
                    xinshoukuang.SetActive(false);
                }
            }
        }
        if (level == 3)
        {
            xinshoukuang.SetActive(true);
            textt.text = "相同棋子相邻，会获得强化效果";
            eighttimer += Time.deltaTime;
            if (eighttimer >= 3)
            {
                textt.text = "在接下来的战斗中试试吧！";
            }
            if (eighttimer >= 5)
            {
                xinshoukuang.SetActive(false);
                textt.text = "  ";
            }
        }
        #endregion
        if (!gameOver)
        {
            if (isPlaying)
            {
                timerAttack += Time.deltaTime;
                if (timerAttack >= tAttack && !isDrag && !isMove)
                {
                    //等到所有攻击进行完才结算伤害，进行死亡判定。攻击时不可移动
                    timerAttack = 0;
                    if (level != 1)
                    {
                        isPlaying = false;
                        Attack();
                    }
                    //GenerateNew(7);
                }
                timerAddAct += Time.deltaTime;
                if (timerAddAct >= tAddAct)
                {
                    timerAddAct = 0;
                    if (actTimes + 3 <= actTimesTop)
                        actTimes += 3;
                    else
                        actTimes = actTimesTop;
                }
                timerAddSun += Time.deltaTime;
                if (timerAddSun >= tAddSun)
                {
                    timerAddSun = 0;
                    GenerateSun(Vector3.zero);
                }
            }

        }
        else if (aware < neededAware)
        {
            //游戏结束
            mapRoot.SetActive(false);
            LoseImage.gameObject.SetActive(true);
            LoseNextLevelButton.gameObject.SetActive(true);
        }

    }
    //攻击一个目标（相邻四格）
    public Opponent GetOpponent(GameObject obj, Vector2Int pos)
    {
        List<Vector2Int> sides = map.GetFourNearSides(pos);
        foreach (var side in sides)
        {
            List<GameObject> temp = new List<GameObject>(mapObject.objects[side.x, side.y]);
            foreach (var item in temp)
            {
                if (mapObject.friendSides.Contains(item) && mapObject.enemySides.Contains(obj))
                {
                    return new Opponent(side, item);
                }
                else if (mapObject.friendSides.Contains(obj) && mapObject.enemySides.Contains(item))
                {
                    return new Opponent(side, item);
                }
            }
        }
        return null;
    }

    //攻击周围八格所有目标
    public List<Opponent> GetAllOpponents(GameObject obj, Vector2Int pos)
    {
        List<Vector2Int> sides = map.GetEightSides(pos);
        List<Opponent> result = new();
        foreach (var side in sides)
        {
            List<GameObject> temp = new List<GameObject>(mapObject.objects[side.x, side.y]);
            foreach (var item in temp)
            {
                if (mapObject.friendSides.Contains(item) && mapObject.enemySides.Contains(obj))
                {
                    result.Add(new Opponent(side, item));
                }
                else if (mapObject.friendSides.Contains(obj) && mapObject.enemySides.Contains(item))
                {
                    result.Add(new Opponent(side, item));
                }
            }
        }
        return result;
    }

    void Attack()
    {
        AudioManager.Instance.PlaySfx("attack");
        isAttack = true;
        for (int i = 0; i < mapObject.attackers.Count; i++)
        {
            var obj = mapObject.attackers[i];
            useInvoke(obj, "Attack", null);

        }
        #region 分关卡生成敌人
        if (level == 2)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 2 == 1)
            {
                GenerateNew(10);
            }
        }
        else if (level == 3)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 2 == 1)
            {
                GenerateNew(10);
            }
        }
        else if (level == 4)
        {

            GenerateNew(10);


        }
        else if (level == 5)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 3 == 0)
            {
                GenerateNew(9);
            }
            else
            {
                GenerateNew(10);
            }
        }
        else if (level == 6)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 3 == 0)
            {
                GenerateNew(11);
            }
            else
            {
                GenerateNew(10);
            }
        }
        else if (level == 7)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 3 == 0)
            {
                GenerateNew(11);
            }
            else if (GenerateEnemyNum % 3 == 1)
            {
                GenerateNew(10);
            }
            else if (GenerateEnemyNum % 3 == 2)
            {
                GenerateNew(9);
            }
        }
        else if (level == 8)
        {
            GenerateEnemyNum++;
            if (GenerateEnemyNum % 2 == 0)
            {
                GenerateNew(11);
            }
            else if (GenerateEnemyNum % 2 == 1)
            {
                GenerateNew(9);
            }

        }
        #endregion
        var sequence = DOTween.Sequence();
        sequence.AppendInterval(0.3f);
        sequence.OnComplete(() =>
        {
            JieSuan();

        });
    }

    void JieSuan()
    {
        for (int i = 0; i < map.row; i++)
            for (int j = 0; j < map.col; j++)
            {
                if (friendSides.Contains(map.data[i, j]) || enemySides.Contains(map.data[i, j]))
                {
                    var rolename = Enum.GetName(typeof(role), map.data[i, j]);
                    var role = mapObject.objects[i, j].Find(x => x.tag == rolename);
                    if (role != null)
                    {
                        useInvoke(role, "JieSuan", new object[] { });
                    }
                }
            }
        isAttack = false;
        //结算完可继续移动
        if (!isAutoMove)
            isPlaying = true;
    }
    public void AutoMove(GameObject obj, Vector2Int pos)
    {
        //有得移动才移动
        List<Vector2Int> sides = map.GetFourNearSides(pos);
        foreach (var side in sides)
        {
            if (map.data[side.x, side.y] == 1)
            {
                isPlaying = false;
                isAutoMove = true;
                var type = map.data[pos.x, pos.y];
                map.data[side.x, side.y] = type;
                mapObject.objects[side.x, side.y].Add(obj);
                map.data[pos.x, pos.y] = 1;
                mapObject.objects[pos.x, pos.y].Remove(obj);
                useInvoke(obj, "UpdatePos", new object[] { side.x, side.y });
                var sequence = DOTween.Sequence();

                sequence.Append(obj.transform.DOMove(startPoint.position + new Vector3(side.y * interval, -side.x * interval, 0), 0.5f));
                //移动完才更新数据
                sequence.OnComplete(() =>
                {
                    //outToText();
                    isPlaying = true;
                    isAutoMove = false;
                });
                return;


            }

        }
    }
    public void Repel(GameObject obj, Vector2Int pos, Vector2Int dir)
    {
        //将移动到的位置
        Vector2Int side = new Vector2Int(pos.x + dir.y, pos.y + dir.x);
        bool isValid = true;
        //临界点处理
        if (side.x < 0 || side.x >= map.row || side.y < 0 || side.y >= map.col)
        {
            isValid = false;
        }
        else if (map.data[side.x, side.y] == 0)
        {
            isValid = false;
        }
        if (!isValid)
        {
            List<Vector2Int> neighbors = new List<Vector2Int>();
            //向右
            if (dir.x == 1)
            {
                neighbors = map.GetNeighbours(pos, false);
                neighbors.Add(pos);
                //按列从左向右排序(a.y大于b.y则返回1则a排在b之后，等于返回0，小于返回-1)
                neighbors.Sort((a, b) => a.y.CompareTo(b.y));
                //倒序
                neighbors.Reverse();
            }
            else if (dir.x == -1)
            {
                //获取将进行移动的所有格子的位置
                neighbors = map.GetNeighbours(pos, false);
                neighbors.Add(pos);
                //按列从左向右排序(a.y大于b.y则返回1则a排在b之后，等于返回0，小于返回-1)
                neighbors.Sort((a, b) => a.y.CompareTo(b.y));
            }
            //上
            else if (dir.y == -1)
            {
                //获取将进行移动的所有格子的位置
                neighbors = map.GetNeighbours(pos, true);
                neighbors.Add(pos);
                //按行从上到下排序
                neighbors.Sort((a, b) => a.x.CompareTo(b.x));
            }
            else
            {
                //获取将进行移动的所有格子的位置
                neighbors = map.GetNeighbours(pos, true);
                neighbors.Add(pos);
                //按行从上到下排序
                neighbors.Sort((a, b) => a.x.CompareTo(b.x));
                //倒序
                neighbors.Reverse();
            }
            //移动到另一边的头
            side = neighbors[neighbors.Count - 1];
        }
        if (map.data[side.x, side.y] == 1)
        {
            isPlaying = false;
            isAutoMove = true;
            var type = map.data[pos.x, pos.y];
            map.data[side.x, side.y] = type;
            mapObject.objects[side.x, side.y].Add(obj);
            map.data[pos.x, pos.y] = 1;
            mapObject.objects[pos.x, pos.y].Remove(obj);
            useInvoke(obj, "UpdatePos", new object[] { side.x, side.y });
            var sequence = DOTween.Sequence();

            sequence.Append(obj.transform.DOMove(startPoint.position + new Vector3(side.y * interval, -side.x * interval, 0), 0.5f));
            //移动完才更新数据
            sequence.OnComplete(() =>
            {
                //outToText();
                isPlaying = true;
                isAutoMove = false;
            });
            return;


        }
        else
        {
            return;
        }

    }

    public void Move(int targetRow, int targetCol, Vector2 dir)
    {
        AudioManager.Instance.PlaySfx("move");
        isMove = true;
        //清空强化效果
        foreach (var script in improvedObjs)
        {
            //获取脚本类型
            var scriptType = script.GetType();
            //获取对应方法
            var method = scriptType.GetMethod("Recover");
            if (method != null)
            {
                //使用反射调用方法
                method.Invoke(script, null);
            }
        }
        improvedObjs.Clear();
        List<Vector2Int> neighbors = new List<Vector2Int>();

        //获取将进行移动的所有格子的位置
        neighbors = new List<Vector2Int>();
        Vector3 offset;
        int mapEffect;
        //向右
        if (dir.x == 1)
        {
            neighbors = map.GetNeighbours(new Vector2Int(targetRow, targetCol), false);
            neighbors.Add(new Vector2Int(targetRow, targetCol));
            //按列从左向右排序(a.y大于b.y则返回1则a排在b之后，等于返回0，小于返回-1)
            neighbors.Sort((a, b) => a.y.CompareTo(b.y));
            //倒序
            neighbors.Reverse();
            offset = new Vector3(interval, 0, 0);
            mapEffect = 2;
        }
        else if (dir.x == -1)
        {
            //获取将进行移动的所有格子的位置
            neighbors = map.GetNeighbours(new Vector2Int(targetRow, targetCol), false);
            neighbors.Add(new Vector2Int(targetRow, targetCol));
            //按列从左向右排序(a.y大于b.y则返回1则a排在b之后，等于返回0，小于返回-1)
            neighbors.Sort((a, b) => a.y.CompareTo(b.y));
            offset = new Vector3(-interval, 0, 0);
            mapEffect = 1;
        }
        //上
        else if (dir.y == -1)
        {
            //获取将进行移动的所有格子的位置
            neighbors = map.GetNeighbours(new Vector2Int(targetRow, targetCol), true);
            neighbors.Add(new Vector2Int(targetRow, targetCol));
            //按行从上到下排序
            neighbors.Sort((a, b) => a.x.CompareTo(b.x));
            offset = new Vector3(0, interval, 0);
            mapEffect = 3;
        }
        else
        {
            //获取将进行移动的所有格子的位置
            neighbors = map.GetNeighbours(new Vector2Int(targetRow, targetCol), true);
            neighbors.Add(new Vector2Int(targetRow, targetCol));
            //按行从上到下排序
            neighbors.Sort((a, b) => a.x.CompareTo(b.x));
            //倒序
            neighbors.Reverse();
            offset = new Vector3(0, -interval, 0);
            mapEffect = 4;
        }
        var cell = neighbors[0];
        var tempData = map.data[cell.x, cell.y];
        var tempHaveSun = map.haveSun[cell.x, cell.y];
        List<GameObject> temp = new List<GameObject>(mapObject.objects[cell.x, cell.y]);
        //更新第一个到倒数第二个格子的数据
        for (int i = 0; i < neighbors.Count - 1; i++)
        {
            Vector2Int currentPos = neighbors[i];
            List<GameObject> nextGrid = new List<GameObject>(mapObject.objects[neighbors[i + 1].x, neighbors[i + 1].y]);
            map.data[currentPos.x, currentPos.y]
                = map.data[neighbors[i + 1].x, neighbors[i + 1].y];
            map.haveSun[currentPos.x, currentPos.y]
                = map.haveSun[neighbors[i + 1].x, neighbors[i + 1].y];
            mapObject.objects[currentPos.x, currentPos.y].Clear();
            mapObject.objects[currentPos.x, currentPos.y] = nextGrid;
            //for(int j=0;j<mapObject.objects[neighbors[j].x, neighbors[j].y].Count;j++)
            //{
            for (int j = 0; j < mapObject.objects[currentPos.x, currentPos.y].Count; j++)
            {
                var obj = mapObject.objects[currentPos.x, currentPos.y][j];
                useInvoke(obj, "UpdatePos", new object[] { currentPos.x, currentPos.y });

            }

            //}
        }
        //更新最后一个格子的数据
        map.data[neighbors[neighbors.Count - 1].x, neighbors[neighbors.Count - 1].y]
            = tempData;
        map.haveSun[neighbors[neighbors.Count - 1].x, neighbors[neighbors.Count - 1].y]
            = tempHaveSun;
        mapObject.objects[neighbors[neighbors.Count - 1].x, neighbors[neighbors.Count - 1].y].Clear();
        //实例化最后一个物体
        for (int i = 0; i < temp.Count; i++)
        {
            GameObject obj = temp[i];

            Vector3 dest;
            if (neighbors.Count >= 2)
                dest = mapObject.objects[neighbors[neighbors.Count - 2].x,
                   neighbors[neighbors.Count - 2].y][0].transform.position;
            else
                dest = temp[0].transform.position;
            GameObject _obj = Instantiate(obj, mapRoot.transform);
            _obj.transform.position = dest - offset;


            mapObject.objects[neighbors[neighbors.Count - 1].x, neighbors[neighbors.Count - 1].y].Add(_obj);
            useInvoke(_obj, "UpdatePos", new object[] { neighbors[neighbors.Count - 1].x, neighbors[neighbors.Count - 1].y });
            //if(obj.CompareTag("NeckDevil"))
            //{

            //}
            if (mapObject.attackers.Contains(obj))
            {
                mapObject.attackers.Remove(obj);
                mapObject.attackers.Add(_obj);
            }
            if (mapObject.friendSides.Contains(obj))
            {
                mapObject.friendSides.Remove(obj);
                mapObject.friendSides.Add(_obj);
            }
            else if (mapObject.enemySides.Contains(obj))
            {
                mapObject.enemySides.Remove(obj);
                mapObject.enemySides.Add(_obj);
            }
        }
        //移动物体
        for (int i = 0; i < neighbors.Count; i++)
        {
            List<GameObject> grid = mapObject.objects[neighbors[i].x, neighbors[i].y];


            //Vector3 dest;
            //if (i == 0)
            //    dest = temp[0].transform.position;
            //else
            //    dest = mapObject.objects[neighbors[i - 1].x, neighbors[i - 1].y][0].transform.position;
            for (int j = 0; j < grid.Count; j++)
            {
                if (i == neighbors.Count - 1)
                {
                    if (haveMoveEffect.Contains(tempData) && !grid[j].CompareTag("Sun"))
                    {
                        if (grid[j].tag == "Ground")
                        {
                            grid[j].GetComponent<SpriteRenderer>().material = Resources.Load<Material>("Materials/GroundDissolve");
                            grid[j].GetComponent<GroundDissolve>().a = mapEffect;
                            grid[j].GetComponent<GroundDissolve>().kind = tempData;
                            grid[j].GetComponent<GroundDissolve>().isChange();
                            grid[j].GetComponent<GroundDissolve>().isEnd = false;
                        }
                        else
                        {
                            GroundDissolve dissolve = grid.Find(x => x.CompareTag("Ground")).GetComponent<GroundDissolve>();
                            if (dissolve == null)
                            {
                                Debug.Log(grid.Find(x => x.CompareTag("Ground")) + " disslove not found");

                            }
                            grid[j].GetComponent<SpriteRenderer>().material = Resources.Load<Material>("Materials/" + ((role)tempData).ToString() + "Dissolve");
                            grid[j].GetComponent<RoleDissolve>().grounddissolve = dissolve;
                            grid[j].GetComponent<RoleDissolve>().isChange();
                        }
                    }
                    else
                    {
                        Color color = grid[j].GetComponent<SpriteRenderer>().color;
                        color.a = 0;
                        grid[j].GetComponent<SpriteRenderer>().color = color;
                        grid[j].GetComponent<SpriteRenderer>().DOFade(1, duration);

                    }
                }
                grid[j].transform.DOMove(grid[j].transform.position + offset, duration);

            }
        }
        //销毁弃用的第一个物体
        for (int i = 0; i < temp.Count; i++)
        {
            var sequence = DOTween.Sequence();
            sequence.Append(temp[i].transform.DOMove(temp[i].transform.position + offset, duration));
            if (haveMoveEffect.Contains(tempData) && temp[i].tag != "Sun")
            {
                GroundDissolve dissolve = temp.Find(x => x.tag == "Ground").GetComponent<GroundDissolve>();

                if (temp[i].tag == "Ground")
                {
                    temp[i].GetComponent<SpriteRenderer>().material = Resources.Load<Material>("Materials/GroundDissolve");
                    temp[i].GetComponent<GroundDissolve>().a = -mapEffect;
                    temp[i].GetComponent<GroundDissolve>().kind = tempData;
                    temp[i].GetComponent<GroundDissolve>().isChange();
                    temp[i].GetComponent<GroundDissolve>().isEnd = false;
                }
                else
                {
                    temp[i].GetComponent<SpriteRenderer>().material = Resources.Load<Material>("Materials/" + ((role)tempData).ToString() + "Dissolve");
                    temp[i].GetComponent<RoleDissolve>().grounddissolve = dissolve;
                    temp[i].GetComponent<RoleDissolve>().isChange();
                }
            }
            else
            {
                sequence.Append(temp[i].GetComponent<SpriteRenderer>().DOFade(0, duration));
            }

            sequence.OnComplete(() =>
            {
                for (int i = 0; i < temp.Count; i++)
                {
                    Destroy(temp[i]);
                    //outToText();

                }
                isMove = false;
                //收集意识判断
                RaiseAware();
                //进行强化判断
                improved = new bool[map.row, map.col];
                for (int i = 0; i < map.data.GetLength(0); i++)
                {
                    for (int j = 0; j < map.data.GetLength(1); j++)
                    {

                        improve(i, j);
                    }
                }
                //更新地刺
                UpdateThorn();
                //outToText();
            });
        }

    }
    public void RecoverMaterial(Vector2Int pos)
    {
        var grid = mapObject.objects[pos.x, pos.y];
        foreach (var obj in grid)
        {
            obj.GetComponent<SpriteRenderer>().material = defaultMaterial;
        }

    }
    public void RaiseAware()
    {
        Vector2Int playerPos = map.GetPlayer();
        List<Vector2Int> sides = map.GetFourNearSides(playerPos);
        for (int i = 0; i < sides.Count; i++)
        {
            if (map.data[sides[i].x, sides[i].y] == 2)
            {
                Remove(sides[i]);
            }
        }
    }
    public void Purchase(int spend)
    {
        money -= spend;
        if (actTimes + 2 <= actTimesTop)
            actTimes += 2;
        else
            actTimes = actTimesTop;

    }
    //生成新物体
    public void GenerateNew(int type)
    {
        AudioManager.Instance.PlaySfx("generate");
        var pos = map.GenerateNew(type);
        if (pos[0] != -1)
            GenerateNew(pos, type);
    }

    //生成单个物体
    void GenerateNew(Vector2Int pos, int type)
    {
        GameObject obj;
        {
            obj = Resources.Load<GameObject>("Prefabs/" + ((role)type).ToString());
        }
        obj = Instantiate(obj, mapRoot.transform);
        obj.transform.position = startPoint.position + new Vector3(pos[1] * interval, -pos[0] * interval, 0);
        //生成动画
        if (!haveGenerateComic.Contains(type))
        {
            obj.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
            obj.GetComponent<SpriteRenderer>().DOFade(1, 0.5f);
        }
        useInvoke(obj, "Init", new object[] { pos[0], pos[1], this });
        mapObject.objects[pos[0], pos[1]].Add(obj);
        if (attackers.Contains(type))
        {
            mapObject.attackers.Add(obj);
        }
        if (friendSides.Contains(type))
        {
            mapObject.friendSides.Add(obj);
        }
        else if (enemySides.Contains(type))
        {
            mapObject.enemySides.Add(obj);
        }
        improve(pos[0], pos[1]);
        UpdateThorn();
    }
    void UpdateThorn()
    {
        //更新地刺
        GameObject[] necks = GameObject.FindGameObjectsWithTag("NeckDevil");
        if (necks.Length > 0)
        {
            foreach (var neck in necks)
            {
                neck.GetComponent<NeckDevil>().UpdateThorn();
            }
        }
    }
    public void GenerateAware(Vector3 startPos)
    {
        AudioManager.Instance.PlaySfx("generateAware");
        var pos = map.GenerateNew(2);
        if (pos[0] != -1)
            GenerateSunOrAware(false, startPos, pos);
    }
    public void GenerateSun(Vector3 startPos)
    {
        var pos = map.GenerateSun();
        if (pos[0] != -1)
            GenerateSunOrAware(true, startPos, pos);
    }
    public void GenerateSunOrAware(bool isSun, Vector3 startPos, Vector2Int pos)
    {
        //曲线运动到指定位置
        GameObject obj;
        if (isSun)
            obj = Resources.Load<GameObject>("Prefabs/sun");
        else
            obj = Resources.Load<GameObject>("Prefabs/Aware");

        obj = Instantiate(obj, mapRoot.transform);
        obj.transform.position = startPos;
        useInvoke(obj, "Init", new object[] { pos[0], pos[1], this });
        Vector3 targetPos = startPoint.position + new Vector3(pos[1] * interval, -pos[0] * interval, 0);
        var sequence = DOTween.Sequence();
        JumpTo(sequence, obj, targetPos);


        //sequence.Append(obj.transform.DOMove(startPoint.position + new Vector3(pos[1] * interval, -pos[0] * interval, 0), 0.5f));
        mapObject.objects[pos[0], pos[1]].Add(obj);
        sequence.OnComplete(() =>
        {
            RaiseAware();

        });
    }

    //初始化地块
    public void Generate()
    {
        var sequence = DOTween.Sequence();

        for (int i = 0; i < map.data.GetLength(0); i++)
        {
            for (int j = 0; j < map.data.GetLength(1); j++)
            {
                mapObject.objects[i, j] = new List<GameObject>();
                if (map.data[i, j] != 0)
                {
                    //初始化地块
                    GameObject obj;
                    int rand = UnityEngine.Random.Range(0, 8);
                    Sprite sprite = Resources.Load<Sprite>("Arts/Ground/ground_" + rand.ToString());
                    obj = Resources.Load<GameObject>("Prefabs/ground");
                    obj.GetComponent<SpriteRenderer>().sprite = sprite;
                    //obj.GetComponent<Ground>().spriteName = "ground_" + rand.ToString();
                    obj = Instantiate(obj, mapRoot.transform);
                    obj.transform.position = startPoint.position + new Vector3(j * interval, -i * interval, 0);
                    obj.GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
                    sequence.Append(obj.GetComponent<SpriteRenderer>().DOFade(1, duration));
                    useInvoke(obj, "Init", new object[] { i, j, this });

                    mapObject.objects[i, j].Add(obj);

                }
                if (level == 1)
                {
                    if (map.data[i, j] == 3)

                    {
                        GenerateNew(new Vector2Int(i, j), 3);

                    }
                }
            }

        }
        sequence.OnComplete(() =>
        {

            if (level == 1)
            {
                map.haveSun[1, 5] = true;
                map.haveSun[3, 2] = true;
                GenerateSunOrAware(true, Vector3.zero, new Vector2Int(1, 5));
                GenerateSunOrAware(true, Vector3.zero, new Vector2Int(3, 2));
            }
            else
            {
                //初始化玩家位置
                GenerateNew(3);
                for (int i = 0; i < startMoney; i++)
                {
                    GenerateSun(Vector3.zero);
                }
            }
            isPlaying = true;
            //outToText();
        });
    }
    //强化两种相邻相同元素，修正无需强化的格子
    public void improve(int i, int j)
    {
        var type = map.data[i, j];
        if (improveable.Contains(type) && !improved[i, j])
        {
            List<Vector2Int> sides = map.GetFourNearSides(new Vector2Int(i, j));
            foreach (var side in sides)
            {
                if (map.data[side.x, side.y] == type && !improved[side.x, side.y])
                {
                    improved[i, j] = true;
                    improved[side.x, side.y] = true;
                    for (int x = 0; x < mapObject.objects[i, j].Count; x++)
                        useInvoke(mapObject.objects[i, j][x], "Improve", null);
                    for (int x = 0; x < mapObject.objects[side.x, side.y].Count; x++)
                        useInvoke(mapObject.objects[side.x, side.y][x], "Improve", null);
                    return;
                }
            }
        }

    }
    public void Remove(Vector2Int pos)
    {
        int type = map.data[pos.x, pos.y];

        GameObject obj = mapObject.objects[pos.x, pos.y].Find(x => x.tag == ((role)type).ToString());
        var sequence = DOTween.Sequence();
        if (obj != null)
        {
            //变为空地块
            map.data[pos.x, pos.y] = 1;
            mapObject.objects[pos.x, pos.y].Remove(obj);
            if (mapObject.attackers.Contains(obj))
            {
                mapObject.attackers.Remove(obj);
            }
            if (mapObject.friendSides.Contains(obj))
            {
                mapObject.friendSides.Remove(obj);
            }
            else if (mapObject.enemySides.Contains(obj))
            {
                mapObject.enemySides.Remove(obj);
            }
            //清空强化效果
            foreach (var script in improvedObjs)
            {
                //获取脚本类型
                var scriptType = script.GetType();
                //获取对应方法
                var method = scriptType.GetMethod("Recover");
                if (method != null)
                {
                    //使用反射调用方法
                    method.Invoke(script, null);
                }
            }
            improvedObjs.Clear();
            //进行强化判断
            improved = new bool[map.row, map.col];
            for (int i = 0; i < map.data.GetLength(0); i++)
            {
                for (int j = 0; j < map.data.GetLength(1); j++)
                {

                    improve(i, j);
                }
            }

            if (type != 2)
            {
                if (!haveDeathComic.Contains(type))
                    sequence.Append(obj.GetComponent<SpriteRenderer>().DOFade(0, duration * 5)).Join(obj.transform.DOScale(0, duration * 5));

            }
            else
            {
                //收集意识
                AudioManager.Instance.PlaySfx("absorb");
                var playerPos = map.GetPlayer();
                Vector3 targetPos = startPoint.position + new Vector3(playerPos.y * interval, -playerPos.x * interval, 0);
                obj.GetComponent<Animator>().SetBool("isGain", true);
                var player = GameObject.FindGameObjectWithTag("Player");
                player.GetComponent<Animator>().SetTrigger("isAbsorb");
                sequence.Append(obj.transform.DOMove(targetPos, 0.5f));
                //sequence.SetDelay(1.5f);
            }
        }
        sequence.OnComplete(() =>
        {
            Destroy(obj);
            if (type == 2)
            {
                aware++;
            }
            UpdateThorn();
        });
    }
    public void RemoveSun(Vector2Int pos)
    {
        map.haveSun[pos.x, pos.y] = false;
        var sun = mapObject.objects[pos.x, pos.y].Find(x => x.tag == "Sun");
        var sequence = DOTween.Sequence();
        if (sun != null)
        {
            mapObject.objects[pos.x, pos.y].Remove(sun);
            Vector3 targetPos = moneyGrid.position;
            //JumpTo(sequence, sun, targetPos);
            sequence.Append(sun.transform.DOMove(targetPos, 0.4f));
        }
        sequence.OnComplete(() =>
        {
            money += 25;
            Destroy(sun);
        });
    }
    public void JumpTo(Sequence sequence, GameObject obj, Vector3 targetPos)
    {
        Vector3 centerPos = (obj.transform.position + targetPos) / 2;
        float distance = Vector3.Distance(obj.transform.position, targetPos);
        centerPos.y += (distance / 3);
        sequence.Append(obj.transform.DOPath(new Vector3[] { obj.transform.position, centerPos, targetPos },
            1, PathType.CatmullRom).SetEase(Ease.OutQuad));
        //在原位置的基础上移动
        //sequence.Append(obj.transform.DOMoveY(0.2f, 0.1f)).SetRelative();
        //sequence.Append(obj.transform.DOMoveY(-0.2f, 0.1f)).SetRelative();
    }
    public void useInvoke(GameObject obj, string funcName, object[] paras)
    {
        //获取所有自定义脚本
        var scripts = obj.GetComponents<MonoBehaviour>();
        foreach (var script in scripts)
        {
            //获取脚本类型
            var scriptType = script.GetType();
            //获取对应方法
            var method = scriptType.GetMethod(funcName);
            if (method != null)
            {
                //使用反射调用方法
                method.Invoke(script, paras);
                if (funcName == "Improve")
                {
                    improvedObjs.Add(script);
                }
            }
        }
    }
    void outToText()
    {
        string str = "";
        for (int i = 0; i < map.data.GetLength(0); i++)
        {
            for (int j = 0; j < map.data.GetLength(1); j++)
            {
                str += map.data[i, j].ToString() + " ";
            }
            str += "\n";
        }
        Debug.Log(str);
    }
    public void GoToNextLevel()
    {
        if (aware < neededAware)
        {
            TransitionManager.Instance.LoadScene(level + 1, "RectangleGrid", 0);

        }
        //SceneManager.LoadScene((level-1).ToString());
        //胜利加载下一关
        else if (level != 8)
        {
            TransitionManager.Instance.LoadScene(level + 2, "RectangleGrid", 0);
            PlayerPrefs.SetInt("MaxLevel", level + 1);
        }
        //最高关卡
        else if (level == 8)
        {
            TransitionManager.Instance.LoadScene(1, "Fade", 0);
            AudioManager.Instance.PlayMusic("startBgm");
            AudioManager.Instance.musicSource.loop = true;
            PlayerPrefs.SetInt("MaxLevel", level);
        }
    }
}
