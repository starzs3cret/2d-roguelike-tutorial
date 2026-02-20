using UnityEngine;

public class CellObject : MonoBehaviour

{
    public bool IsDebug = false;
    public virtual void PlayerEntered()
    {
        // Default implementation does nothing
    }

    protected Vector2Int m_Cell;

    public virtual void Init(Vector2Int cell)
    {
        m_Cell = cell;
    }

    public virtual bool PlayerWantToEnter()
    {
        return true;
    }

}
