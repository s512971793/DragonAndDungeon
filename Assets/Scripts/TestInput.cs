using UnityEngine;

public class TestInput : MonoBehaviour
{
    public UnitController playerUnit;

    private void Update()
    {
        if (playerUnit == null || playerUnit.IsMoving) return;

        Vector2Int input = Vector2Int.zero;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            input = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            input = Vector2Int.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            input = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            input = Vector2Int.right;

        if (input != Vector2Int.zero)
        {
            Vector2Int targetPos = playerUnit.CurrentGridPos + input;
            playerUnit.TryMoveTo(targetPos);
        }
    }
}