using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class MapGround : MonoBehaviour
{
    public int row;
    public int col;
    public GameStart game;

    public void Init(int r, int c, GameStart g)
    {
        row = r;
        col = c;
        game = g;
    }
    public void UpdatePos(int r, int c)
    {
        row = r;
        col = c;
    }
    // Start is called before the first frame update
    void Start()
    {
    }

    public void RecoverMaterial()
    {
        game.RecoverMaterial(new Vector2Int(row, col));
    }
}
