using UnityEngine;
using UnityEngine.Tilemaps;

public class ObstacleObject : CellObject
{
    public override void PlayerEntered()
    {
        base.PlayerEntered();
        if (IsDebug)
        {
            Debug.Log("Player has entered a obstacle!");
        }
    }

    public Tile m_Tile;

    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        GameManager.Instance.m_BoardManager.SetCellTile(cell, m_Tile);
    }

    public override bool PlayerWantToEnter()
    {
        if (IsDebug)
        {
            Debug.Log("Player can't enter a obstacle!");
        }
        return false;
    }
}