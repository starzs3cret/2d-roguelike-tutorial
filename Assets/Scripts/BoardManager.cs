using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;




public class BoardManager : MonoBehaviour
{

    private Tilemap m_Tilemap;

    public int Width = 10;
    public int Height = 10;
    public Tile[] GroundTiles;
    public Tile[] WallTiles;
    public Sprite[] FoodSmall;
    public Sprite[] FoodBig;
    public Sprite[] Obstacle;
    public Sprite[] ObstacleDamaged;

    private Grid m_Grid;
    public PlayerController PlayerController;
    private GameObject FoodPrefab;
    private GameObject ObstaclePrefab;

    private List<Vector2Int> m_EmptyCellList;



    public class CellData
    {
        public bool isPassable;
        public CellObject ContainedObject;
    }

    private CellData[,] m_BoardData;

    public Vector3 CellToWorld(Vector2Int cellIndex)
    {
        return m_Grid.GetCellCenterWorld((Vector3Int)cellIndex);
    }

    public CellData GetCellData(Vector2Int cellIndex)
    {
        if (cellIndex.x < 0 || cellIndex.x >= Width || cellIndex.y < 0 || cellIndex.y >= Height)
        {
            return null;
        }
        return m_BoardData[cellIndex.x, cellIndex.y];
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Init()
    {
        m_Tilemap = GetComponentInChildren<Tilemap>();
        m_BoardData = new CellData[Width, Height];
        m_Grid = GetComponentInChildren<Grid>();


        m_EmptyCellList = new List<Vector2Int>();

        if (IsDebug)
        {
            Debug.Log("BoardManager: Start");
        }
        for (int y = 0; y < Height; ++y)
        {
            if (IsDebug)
            {
                Debug.Log("BoardManager: Start: y = " + y);
            }

            for (int x = 0; x < Width; ++x)
            {
                if (IsDebug)
                {
                    Debug.Log("BoardManager: Start: x = " + x);
                }

                Tile tile = ScriptableObject.CreateInstance<Tile>();
                m_BoardData[x, y] = new CellData();

                if (x == 0 || x == Width - 1 || y == 0 || y == Height - 1)
                {
                    tile = WallTiles[Random.Range(0, WallTiles.Length)];
                    m_BoardData[x, y].isPassable = false;
                }
                else
                {
                    tile = GroundTiles[Random.Range(0, GroundTiles.Length)];
                    m_BoardData[x, y].isPassable = true;
                    m_EmptyCellList.Add(new Vector2Int(x, y));
                }

                m_Tilemap.SetTile(new Vector3Int(x, y, 0), tile);

            }
        }
        m_EmptyCellList.Remove(new Vector2Int(1, 1));
        GenerateFood();
        GenerateWall();
    }


    void GenerateFood()
    {
        int foodCount = Random.Range(5, 12);
        for (int i = 0; i < foodCount; ++i)
        {
            int randomIndex = Random.Range(0, m_EmptyCellList.Count);
            Vector2Int coord = m_EmptyCellList[randomIndex];
            CellData data = m_BoardData[coord.x, coord.y];
            if (data.ContainedObject == null)
            {
                RandomFoodPrefab(coord);
                if (IsDebug)
                {
                    Debug.Log("BoardManager: GenerateFood: Spawn food at " + coord);
                }
            }
        }
    }

    private void RandomFoodPrefab(Vector2Int position)
    {
        FoodObject.FoodType foodType = Random.Range(0, 2) == 0 ? FoodObject.FoodType.Small : FoodObject.FoodType.Big;
        Sprite sprite = foodType == FoodObject.FoodType.Small ? FoodSmall[Random.Range(0, FoodSmall.Length)] : FoodBig[Random.Range(0, FoodBig.Length)];

        GameObject go = new GameObject("Food");
        FoodObject food = go.AddComponent<FoodObject>();
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();

        renderer.sprite = sprite;
        renderer.sortingOrder = 9; // Ensure food is rendered above the ground tiles
        food.foodType = foodType;

        AddObject(food, position);
    }

    void GenerateWall()
    {
        int wallCount = Random.Range(10, 20);
        for (int i = 0; i < wallCount; ++i)
        {
            int randomIndex = Random.Range(0, m_EmptyCellList.Count);
            Vector2Int coord = m_EmptyCellList[randomIndex];
            CellData data = m_BoardData[coord.x, coord.y];
            if (data.ContainedObject == null)
            {
                RandomWallPrefab(coord);
                if (IsDebug)
                {
                    Debug.Log("BoardManager: GenerateWall: Spawn wall at " + coord);
                }
            }
        }
    }

    private void RandomWallPrefab(Vector2Int position)
    {
        int index = Random.Range(0, Obstacle.Length);
        Sprite sprite = Obstacle.Length > 0 ? Obstacle[index] : null;
        Sprite spriteDamaged = ObstacleDamaged.Length > 0 ? ObstacleDamaged[index] : null;

        GameObject go = new GameObject("Obstacle");
        ObstacleObject wall = go.AddComponent<ObstacleObject>();
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();

        renderer.sprite = sprite;
        renderer.sortingOrder = 9;
        wall.m_SpriteDamaged = spriteDamaged;

        AddObject(wall, position);
    }

    private void AddObject(CellObject obj, Vector2Int position)
    {
        CellData data = m_BoardData[position.x, position.y];
        data.ContainedObject = obj;
        obj.transform.position = CellToWorld(position);
        obj.IsDebug = IsDebug;
        obj.Init(position);
    }

    public void SetCellTile(Vector2Int cellIndex, Tile tile)
    {
        m_Tilemap.SetTile(new Vector3Int(cellIndex.x, cellIndex.y, 0), tile);
    }

    public Tile GetCellTile(Vector2Int cellIndex)
    {
        return m_Tilemap.GetTile<Tile>(new Vector3Int(cellIndex.x, cellIndex.y, 0));
    }

    public bool IsDebug = false;
}
