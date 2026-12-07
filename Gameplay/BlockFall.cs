using UnityEngine;
using System.Collections.Generic;

public class BlockFall : MonoBehaviour
{
    public int gridX;
    public int gridY;

    public bool isFalling = true;
    private float fallSpeed = 1200f; // 픽셀/초

    RectTransform rectTransform;
    public GridManager gridManager;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    void Update()
    {
        if (!isFalling) return;

        if (gridManager == null) gridManager = BlockSpawner.Instance.gridManager;

        int targetY = gridY;
        // 아래가 비어 있으면 계속 내림
        while (targetY > 0 && gridManager.gridBlocks[gridX, targetY - 1] == null)
            targetY--;

        Vector2 targetPos = gridManager.GetUIPosition(gridX, targetY);

        rectTransform.anchoredPosition = Vector2.MoveTowards(
            rectTransform.anchoredPosition, targetPos, fallSpeed * Time.deltaTime);

        if (Vector2.Distance(rectTransform.anchoredPosition, targetPos) < 0.5f)
        {
            if (gridY != targetY)
            {
                if (gridManager.gridBlocks[gridX, gridY] == rectTransform)
                    gridManager.gridBlocks[gridX, gridY] = null;

                gridY = targetY;
                gridManager.gridBlocks[gridX, gridY] = rectTransform;
            }

            if (gridY == 0 || gridManager.gridBlocks[gridX, gridY - 1] != null)
            {
                if (isFalling)
                {
                    isFalling = false;
                    SoundManager.Instance.PlayGameSound(SoundManager.Instance.drop);
                    gridManager.NotifyBlockSettled(new Vector2Int(gridX, gridY));

                    if (gridY == gridManager.height - 1)
                    {
                        // 병합이 안 될 예정이라면 → 게임오버
                        var curRect = gridManager.gridBlocks[gridX, gridY];
                        if (curRect != null)
                        {
                            var block = curRect.GetComponent<Block>();
                            if (block != null)
                            {
                                List<Vector2Int> group = new List<Vector2Int>();
                                gridManager.FindConnectedBlocks(gridX, gridY, block.value, group);
                                if (group.Count < 2) // 병합이 안 될 예정이면
                                {
                                    GameManager.Instance.GameOver();
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}