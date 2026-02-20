using UnityEngine;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public BoardManager m_BoardManager;
    public TurnManager TurnManager { get; private set; }
    public PlayerController m_PlayerController;

    private int m_FoodAmount = 100;

    public UIDocument UIdoc;
    private Label m_FoodLabel;


    public bool IsDebug = false;

    void Start()
    {
        TurnManager = gameObject.GetComponent<TurnManager>();
        TurnManager.OnTick += OnTurnHappen;

        m_BoardManager.Init();
        m_PlayerController.Spawn(m_BoardManager, new Vector2Int(1, 1));
        m_FoodLabel = UIdoc.rootVisualElement.Q<Label>("FoodLabel");
        UpdateFood(0);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void UpdateFood(int increaseFoodBy)
    {
        m_FoodAmount += increaseFoodBy;
        m_FoodLabel.text = "Food : " + m_FoodAmount;
    }

    void OnTurnHappen()
    {
        UpdateFood(-1);
        if (IsDebug)
        {
            Debug.Log("GameManager: OnTurnHappen: m_FoodAmount = " + m_FoodAmount);
        }
    }
}
