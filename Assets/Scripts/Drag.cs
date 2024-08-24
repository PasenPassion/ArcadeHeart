using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class Drag : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public int row;
    public int col;
    public GameStart game;
    Vector2 startPos;
    bool isDrag;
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
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!game.isDrag && game.isPlaying && game.actTimes > 0)
        {
            game.isDrag = true;
            isDrag = true;
            startPos = eventData.position;
        }

    }

    public void OnDrag(PointerEventData eventData)
    {
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isDrag)
        {
            isDrag = false;
            game.isDrag = false;
            game.actTimes--;
            Vector2 endPos = eventData.position;
            Vector2 offset = endPos - startPos;
            Vector2 dir;
            if (offset.x > -offset.y && offset.x < offset.y)
            {
                //ио
                dir = new Vector2(0, -1);
            }
            else if (offset.x > offset.y && offset.x < -offset.y)
            {
                //об
                dir = new Vector2(0, 1);
            }
            else if (offset.y > offset.x && offset.y < -offset.x)
            {
                //вС
                dir = new Vector2(-1, 0);
            }
            else if (offset.y < offset.x && offset.y > -offset.x)
            {
                //ср
                dir = new Vector2(1, 0);
            }
            else
            {
                return;
            }
            game.Move(row, col, dir);

        }

    }
}
