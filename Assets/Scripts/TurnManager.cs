using UnityEngine;

public class TurnManager : MonoBehaviour
{
    private int m_TurnCount;
    public bool IsDebug = false;
    public event System.Action OnTick;

    public TurnManager()
    {
        m_TurnCount = 0;
    }

    public void Tick()
    {

        m_TurnCount++;
        if (IsDebug)
        {
            Debug.Log("TurnManager: Tick: m_TurnCount = " + m_TurnCount);
        }
        OnTick?.Invoke();
    }
}