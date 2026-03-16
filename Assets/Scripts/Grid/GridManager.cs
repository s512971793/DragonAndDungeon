using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    public int gridWidth = 10;
    public int gridHeight = 10;

    private Tilemap tilemap;
    private Grid grid;

    // 存储每个格子的信息
    private CellData[,] cells;

    public class CellData
        {
        public Vector2Int gridPosition;
        public Vector3 worldPosition;
        public bool isWalkable = true;
        public bool hasUnit = false;
    }
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        
        grid = GetComponent<Grid>();
        tilemap = GetComponentInChildren<Tilemap>();
        
        InitializeGrid();
    }
    
    // 初始化网格数据
    void InitializeGrid()
    {
        cells = new CellData[gridWidth, gridHeight];
        
        for (int x = 0; x < gridWidth; x++)
        {
            for (int y = 0; y < gridHeight; y++)
            {
                Vector2Int gridPos = new Vector2Int(x, y);
                Vector3 worldPos = GridToWorldPosition(gridPos);
                
                cells[x, y] = new CellData
                {
                    gridPosition = gridPos,
                    worldPosition = worldPos,
                    isWalkable = IsTileWalkable(gridPos),
                    hasUnit = false
                };
            }
        }
    }
    
    // 网格坐标转世界坐标
    public Vector3 GridToWorldPosition(Vector2Int gridPos)
    {
        return grid.CellToWorld(new Vector3Int(gridPos.x, gridPos.y, 0))
               + new Vector3(0.5f, 0.5f, 0); // 居中偏移
    }

    // 世界坐标转网格坐标
    public Vector2Int WorldToGridPosition(Vector3 worldPos)
    {
        Vector3Int cellPos = grid.WorldToCell(worldPos);
        return new Vector2Int(cellPos.x, cellPos.y);
    }

    // 检查格子是否可行走
    bool IsTileWalkable(Vector2Int gridPos)
    {
        if (gridPos.x < 0 || gridPos.x >= gridWidth ||
            gridPos.y < 0 || gridPos.y >= gridHeight)
            return false;

        // 这里可以检查是否有墙壁 tile
        // 暂时全部可行走
        return true;
    }

    // 获取格子数据
    public CellData GetCellData(Vector2Int gridPos)
    {
        if (gridPos.x < 0 || gridPos.x >= gridWidth ||
            gridPos.y < 0 || gridPos.y >= gridHeight)
            return null;

        return cells[gridPos.x, gridPos.y];
    }

    // 检查格子是否可移动
    public bool CanMoveTo(Vector2Int gridPos)
    {
        CellData cell = GetCellData(gridPos);
        return cell != null && cell.isWalkable && !cell.hasUnit;
    }

    // 设置格子占用状态
    public void SetUnitOccupied(Vector2Int gridPos, bool occupied)
    {
        CellData cell = GetCellData(gridPos);
        if (cell != null)
            cell.hasUnit = occupied;
    }

    // 获取相邻格子（上下左右）
    public List<Vector2Int> GetAdjacentCells(Vector2Int gridPos)
    {
        List<Vector2Int> adjacent = new List<Vector2Int>();

        Vector2Int[] directions = new Vector2Int[]
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };

        foreach (var dir in directions)
        {
            Vector2Int neighbor = gridPos + dir;
            if (CanMoveTo(neighbor))
                adjacent.Add(neighbor);
        }

        return adjacent;
    }
}