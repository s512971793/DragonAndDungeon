using UnityEngine;
using System.Collections;

[RequireComponent(typeof(SpriteRenderer))]
public class UnitController : MonoBehaviour
{
    [Header("Unit Settings")]
    public string unitName = "Hero";
    public int moveRange = 3; // 移动范围（格子数）
    public float moveSpeed = 5f; // 移动速度（单位/秒）
    
    [Header("Selection")]
    public bool isSelectable = true;
    public Color selectedColor = Color.yellow;
    public Color normalColor = Color.white;

    private Vector2Int currentGridPos;
    private bool isMoving = false;
    private bool isSelected = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    public Vector2Int CurrentGridPos => currentGridPos;
    public bool IsMoving => isMoving;
    public bool IsSelected => isSelected;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        
        // 初始化位置
        Vector3 worldPos = transform.position;
        currentGridPos = GridManager.Instance.WorldToGridPosition(worldPos);
        
        // 设置格子占用状态
        GridManager.Instance.SetUnitOccupied(currentGridPos, true);
        
        Debug.Log($"[Unit] {unitName} 初始化完成，位置：{currentGridPos}");
    }

    private void Update()
    {
        // 移动中不能操作
        if (isMoving) return;
        
        // 只有被选中的单位才能移动
        if (!isSelected) return;
        
        // 检测鼠标左键点击
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }
        
        // 右键取消选择
        if (Input.GetMouseButtonDown(1))
        {
            Deselect();
        }
    }

    // 处理鼠标点击
    void HandleMouseClick()
    {
        // 从鼠标位置发射射线
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -Camera.main.transform.position.z; // 转换到世界坐标
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
        
        // 获取点击的网格位置
        Vector2Int targetPos = GridManager.Instance.WorldToGridPosition(worldPos);
        
        Debug.Log($"[Unit] 点击目标格子：{targetPos}");
        
        // 尝试移动
        if (TryMoveTo(targetPos))
        {
            Debug.Log($"[Unit] 开始移动到 {targetPos}");
        }
        else
        {
            Debug.Log($"[Unit] 无法移动到 {targetPos}");
        }
    }

    // 尝试移动到目标格子
    public bool TryMoveTo(Vector2Int targetGridPos)
    {
        if (isMoving) return false;
        
        // 检查是否移动范围外
        int distance = Mathf.Abs(targetGridPos.x - currentGridPos.x) + 
                       Mathf.Abs(targetGridPos.y - currentGridPos.y);
        if (distance > moveRange)
        {
            Debug.Log("[Unit] 超出移动范围");
            return false;
        }
        
        // 检查目标格子是否可移动
        if (!GridManager.Instance.CanMoveTo(targetGridPos))
        {
            Debug.Log("[Unit] 目标格子不可移动");
            return false;
        }
        
        // 开始移动
        StartCoroutine(MoveCoroutine(targetGridPos));
        return true;
    }

    // 移动协程
    IEnumerator MoveCoroutine(Vector2Int targetGridPos)
    {
        isMoving = true;
        
        // 释放当前格子占用
        GridManager.Instance.SetUnitOccupied(currentGridPos, false);
        
        Vector3 startPos = transform.position;
        Vector3 targetPos = GridManager.Instance.GridToWorldPosition(targetGridPos);
        
        float distance = Vector3.Distance(startPos, targetPos);
        float duration = distance / moveSpeed;
        float elapsed = 0f;
        
        while (elapsed < duration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / duration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        transform.position = targetPos;
        currentGridPos = targetGridPos;
        
        // 设置新格子占用
        GridManager.Instance.SetUnitOccupied(currentGridPos, true);
        
        isMoving = false;
        
        Debug.Log($"[Unit] {unitName} 移动到 {currentGridPos}");
    }

    // 选择单位
    public void Select()
    {
        if (!isSelectable) return;
        
        isSelected = true;
        spriteRenderer.color = selectedColor;
        Debug.Log($"[Unit] 选中 {unitName}");
    }

    // 取消选择
    public void Deselect()
    {
        isSelected = false;
        spriteRenderer.color = originalColor;
    }

    // 检测是否被点击（用于单位选择）
    private void OnMouseDown()
    {
        if (!isSelectable) return;
        if (isMoving) return;
        
        Select();
    }

    // 高亮显示移动范围（可选功能）
    public void HighlightMoveRange()
    {
        // 后续可以添加高亮逻辑
        Debug.Log($"[Unit] 移动范围：{moveRange} 格");
    }

    private void OnDestroy()
    {
        // 释放格子占用状态
        GridManager.Instance.SetUnitOccupied(currentGridPos, false);
    }
}
