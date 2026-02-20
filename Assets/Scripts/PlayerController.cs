using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private BoardManager m_BoardManager;
    private Vector2Int m_CellPosition;

    public bool IsDebug = false;

    public void Spawn(BoardManager boardManager, Vector2Int cellPosition)
    {
        m_BoardManager = boardManager;
        m_CellPosition = cellPosition;

        if (IsDebug)
        {
            Debug.Log("PlayerController: Spawn: cellPosition = " + cellPosition);
        }
        transform.position = m_BoardManager.CellToWorld(m_CellPosition);
    }

    public void MoveToCell(Vector2Int cellPosition)
    {
        m_CellPosition = cellPosition;
        transform.position = m_BoardManager.CellToWorld(m_CellPosition);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


        MovePlayer();
    }

    private bool m_HasMoved = false;
    private Vector2Int m_LastMoveDirection = Vector2Int.zero;

    private void MovePlayer()
    {
        // Ensure keyboard is available (required for new Input System)

        if (Keyboard.current == null)
        {
            if (IsDebug)
            {
                Debug.LogWarning("PlayerController: Update: Keyboard.current is null. Ensure a keyboard is connected and the new Input System package is properly set up.");
            }
            return;
        }
        m_LastMoveDirection = m_CellPosition;
        m_HasMoved = false;

        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            m_LastMoveDirection += Vector2Int.up;
            m_HasMoved = true;
        }
        else if (Keyboard.current.sKey.wasPressedThisFrame)
        {
            m_LastMoveDirection += Vector2Int.down;
            m_HasMoved = true;
        }
        else if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            m_LastMoveDirection += Vector2Int.left;
            m_HasMoved = true;
        }
        else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            m_LastMoveDirection += Vector2Int.right;
            m_HasMoved = true;
        }

        if (m_HasMoved)
        {
            BoardManager.CellData cellData = m_BoardManager.GetCellData(m_LastMoveDirection);
            if (cellData != null && cellData.isPassable)
            {
                if (IsDebug)
                {
                    Debug.Log("PlayerController: Update: Moving to newCellPosition = " + m_LastMoveDirection);
                }
                GameManager.Instance.TurnManager.Tick();

                if (cellData.ContainedObject == null)
                {
                    MoveToCell(m_LastMoveDirection);
                }

                else if (cellData.ContainedObject.PlayerWantToEnter())
                {
                    MoveToCell(m_LastMoveDirection);
                    cellData.ContainedObject.PlayerEntered();
                }


            }
        }


    }


}