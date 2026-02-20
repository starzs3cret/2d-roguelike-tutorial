using UnityEngine;
using UnityEngine.Tilemaps;

public class ObstacleObject : CellObject
{
    public Tile m_Tile;
    public Sprite m_SpriteDamaged;
    public int MaxHealth = 3;

    private int m_Health;
    private Tile m_OriginalTile;

    public override void PlayerEntered()
    {
        base.PlayerEntered();
        if (IsDebug)
        {
            Debug.Log("Player has entered a obstacle!");
        }
    }



    public override void Init(Vector2Int cell)
    {
        base.Init(cell);
        m_OriginalTile = GameManager.Instance.m_BoardManager.GetCellTile(cell);
        m_Health = MaxHealth;
        GameManager.Instance.m_BoardManager.SetCellTile(cell, m_Tile);
    }

    public override bool PlayerWantToEnter()
    {
        m_Health--;
        if (IsDebug)
        {
            Debug.Log("Player can't enter a obstacle! Health: " + m_Health);
        }

        if (m_Health <= 0)
        {
            GameManager.Instance.m_BoardManager.SetCellTile(m_Cell, m_OriginalTile);

            // Clear the logical reference from the BoardManager
            GameManager.Instance.m_BoardManager.GetCellData(m_Cell).ContainedObject = null;

            Destroy(gameObject);

            if (IsDebug)
            {
                Debug.Log("Obstacle destroyed!");
            }
        }
        else if (m_Health < MaxHealth)
        {
            // Instead of changing the grid tile under the object, change the object's SpriteRenderer
            if (m_SpriteDamaged != null)
            {
                GetComponent<SpriteRenderer>().sprite = m_SpriteDamaged;
            }
            else
            {
                Debug.LogWarning("Obstacle took damage, but m_SpriteDamaged is null! Did you assign the 'Obstacle Damaged' array in your BoardManager Inspector?");
            }

            if (IsDebug)
            {
                Debug.Log("Obstacle damaged!");
            }
        }

        return false;
    }
}