//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using DG.Tweening;

//public class GridManager : MonoBehaviour
//{
//    public int width = 6;
//    public int height = 7;
//    public RectTransform gridPanel; // 반드시 UI Panel
//    public float cellSize = 1.0f; // 사용하지 않아도 됨
//    public BlockSpawner blockSpawner;

//    public RectTransform[,] gridBlocks; // 타입 중요!

//    private bool processingGrid = false;
//    private Coroutine processingCoroutine;

//    private Queue<Vector2Int> blocksToProcess = new Queue<Vector2Int>();

//    private void Awake()
//    {
//        gridBlocks = new RectTransform[width, height];
//    }

//    // UI 좌표(패널 기준) → 블록 칸 위치 반환
//    public Vector2 GetUIPosition(int x, int y)
//    {
//        float cellWidth = gridPanel.rect.width / width;
//        float cellHeight = gridPanel.rect.height / height;
//        float startX = -gridPanel.rect.width / 2f;
//        float startY = -gridPanel.rect.height / 2f;

//        float posX = startX + (x + 0.5f) * cellWidth;
//        float posY = startY + (y + 0.5f) * cellHeight;
//        return new Vector2(posX, posY);
//    }

//    // UI 패널 Local 좌표 → (x, y) 칸 변환
//    public Vector2Int GetGridPosition(Vector2 uiLocalPos)
//    {
//        float cellWidth = gridPanel.rect.width / width;
//        float cellHeight = gridPanel.rect.height / height;
//        int x = Mathf.FloorToInt((uiLocalPos.x + gridPanel.rect.width / 2f) / cellWidth);
//        int y = Mathf.FloorToInt((uiLocalPos.y + gridPanel.rect.height / 2f) / cellHeight);
//        return new Vector2Int(x, y);
//    }

//    // 모든 블록이 정착했는지 확인
//    bool AreAllBlocksSettled()
//    {
//        for (int x = 0; x < width; x++)
//        {
//            for (int y = 0; y < height; y++)
//            {
//                RectTransform blockRect = gridBlocks[x, y];
//                if (blockRect != null)
//                {
//                    BlockFall bf = blockRect.GetComponent<BlockFall>();
//                    if (bf != null && bf.isFalling)
//                        return false;
//                }
//            }
//        }
//        return true;
//    }

//    // 중력 적용
//    public bool ApplyGravity()
//    {
//        bool gravityAppliedThisCall = false;
//        for (int x = 0; x < width; x++)
//        {
//            int lowestEmptyY = 0;
//            while (lowestEmptyY < height && gridBlocks[x, lowestEmptyY] != null)
//                lowestEmptyY++;

//            for (int y = lowestEmptyY + 1; y < height; y++)
//            {
//                RectTransform blockRect = gridBlocks[x, y];
//                if (blockRect != null)
//                {
//                    BlockFall bf = blockRect.GetComponent<BlockFall>();
//                    if (bf != null && !bf.isFalling)
//                    {
//                        gridBlocks[x, y] = null;
//                        gridBlocks[x, lowestEmptyY] = blockRect;

//                        bf.gridX = x;
//                        bf.gridY = lowestEmptyY;
//                        bf.isFalling = true;
//                        gravityAppliedThisCall = true;

//                        lowestEmptyY++;
//                    }
//                }
//            }
//        }
//        return gravityAppliedThisCall;
//    }

//    // 인접한 같은 값 블록 찾기(재귀)
//    public void FindConnectedBlocks(int x, int y, int value, List<Vector2Int> foundBlocks)
//    {
//        Vector2Int cur = new Vector2Int(x, y);
//        if (foundBlocks.Contains(cur)) return;
//        if (x < 0 || x >= width || y < 0 || y >= height) return;

//        RectTransform curT = gridBlocks[x, y];
//        if (curT == null) return;
//        Block block = curT.GetComponent<Block>();
//        if (block == null || block.value != value) return;

//        foundBlocks.Add(cur);

//        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
//        foreach (var dir in dirs)
//            FindConnectedBlocks(x + dir.x, y + dir.y, value, foundBlocks);
//    }

//    IEnumerator ProcessGridRoutine()
//    {
//        processingGrid = true;
//        while (true)
//        {
//            bool performedAction = false;

//            // 1. 중력 적용
//            bool gravityApplied = ApplyGravity();
//            if (gravityApplied)
//            {
//                performedAction = true;
//                yield return new WaitUntil(() => AreAllBlocksSettled());
//                yield return new WaitForSeconds(0.08f);
//            }

//            // 2. 병합 단계
//            int initialQueueCount = blocksToProcess.Count;
//            for (int i = 0; i < initialQueueCount; i++)
//            {
//                Vector2Int currentBlockPos = blocksToProcess.Dequeue();
//                if (MergeOneGroup(currentBlockPos))
//                {
//                    performedAction = true;
//                    yield return new WaitForSeconds(0.25f);
//                    gravityApplied = true;
//                }
//            }

//            if (!performedAction && blocksToProcess.Count == 0)
//                break;
//        }
//        processingGrid = false;
//        blockSpawner?.OnBlockSettled();
//    }

//    //bool MergeOneGroup(Vector2Int blockToProcessPos)
//    //{
//    //    if (blockToProcessPos.x < 0 || blockToProcessPos.x >= width ||
//    //        blockToProcessPos.y < 0 || blockToProcessPos.y >= height)
//    //        return false;

//    //    RectTransform centerRect = gridBlocks[blockToProcessPos.x, blockToProcessPos.y];
//    //    if (centerRect == null) return false;
//    //    Block centerBlock = centerRect.GetComponent<Block>();
//    //    if (centerBlock == null) return false;

//    //    if (centerBlock.value == 2048)
//    //    {
//    //        return false;
//    //    }

//    //    List<Vector2Int> group = new List<Vector2Int>();
//    //    FindConnectedBlocks(blockToProcessPos.x, blockToProcessPos.y, centerBlock.value, group);

//    //    if (group.Count < 2) return false;
//    //    // 병합 대상(가장 y가 낮은)
//    //    Vector2Int mergeTarget = group[0];
//    //    foreach (var pos in group)
//    //    {
//    //        if (pos.y < mergeTarget.y)
//    //            mergeTarget = pos;
//    //    }

//    //    int destroyed = 0;
//    //    foreach (var pos in group)
//    //    {
//    //        if (pos == mergeTarget) continue;
//    //        var t = gridBlocks[pos.x, pos.y];
//    //        if (t != null)
//    //        {
//    //            Destroy(t.gameObject);
//    //            gridBlocks[pos.x, pos.y] = null;
//    //            destroyed++;
//    //        }
//    //    }

//    //    // 소리 추가
//    //    if (destroyed > 0) // ← 실제로 합쳐진 경우에만
//    //    {
//    //        if (group.Count == 2)
//    //            SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeOnce);
//    //        else if (group.Count >= 3)
//    //            SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeCombo);
//    //    }

//    //    RectTransform finalMergeRect = gridBlocks[mergeTarget.x, mergeTarget.y];
//    //    Block finalMergeBlock = finalMergeRect.GetComponent<Block>();

//    //    int baseValue = centerBlock.value;
//    //    int mergedValue = baseValue * (1 << (group.Count - 1));
//    //    mergedValue = Mathf.Clamp(mergedValue, 2, 2048);

//    //    finalMergeBlock.SetValue(mergedValue);
//    //    GameManager.Instance.AddScore(mergedValue);

//    //    foreach (var pos in group)
//    //    {
//    //        if (pos == mergeTarget) continue;
//    //        var t = gridBlocks[pos.x, pos.y];
//    //        if (t != null)
//    //        {
//    //            Destroy(t.gameObject);
//    //            gridBlocks[pos.x, pos.y] = null;
//    //        }
//    //    }

//    //    // 연쇄 병합을 위해 큐에 추가
//    //    blocksToProcess.Enqueue(mergeTarget);
//    //    return true;
//    //}

//    bool MergeOneGroup(Vector2Int blockToProcessPos)
//    {
//        if (blockToProcessPos.x < 0 || blockToProcessPos.x >= width ||
//            blockToProcessPos.y < 0 || blockToProcessPos.y >= height)
//            return false;

//        RectTransform centerRect = gridBlocks[blockToProcessPos.x, blockToProcessPos.y];
//        if (centerRect == null) return false;
//        Block centerBlock = centerRect.GetComponent<Block>();
//        if (centerBlock == null) return false;

//        if (centerBlock.value == 2048) return false;

//        // 1) 그룹 수집
//        List<Vector2Int> group = new List<Vector2Int>();
//        FindConnectedBlocks(blockToProcessPos.x, blockToProcessPos.y, centerBlock.value, group);
//        if (group.Count < 2) return false;

//        // 2) 병합 타겟(가장 y가 낮은)
//        Vector2Int mergeTarget = group[0];
//        foreach (var pos in group)
//            if (pos.y < mergeTarget.y) mergeTarget = pos;

//        RectTransform finalMergeRect = gridBlocks[mergeTarget.x, mergeTarget.y];
//        if (finalMergeRect == null) return false;
//        Block finalMergeBlock = finalMergeRect.GetComponent<Block>();
//        if (finalMergeBlock == null) return false;

//        // 3) 흡수 이펙트를 위한 트윈 수집
//        Vector2 targetPos = GetUIPosition(mergeTarget.x, mergeTarget.y);
//        List<Tween> absorbTweens = new List<Tween>();

//        int actuallyDestroyed = 0;

//        foreach (var pos in group)
//        {
//            if (pos == mergeTarget) continue;

//            var t = gridBlocks[pos.x, pos.y];
//            if (t != null)
//            {
//                // 그 칸은 비움(중력용)
//                gridBlocks[pos.x, pos.y] = null;

//                // 흡수 연출
//                var eff = t.GetComponent<BlockMergeEffect>();
//                if (eff == null) eff = t.gameObject.AddComponent<BlockMergeEffect>();

//                var tw = eff.PlayAbsorbEffect(targetPos, 0.15f)
//                            .OnComplete(() =>
//                            {
//                                if (t != null) Destroy(t.gameObject);
//                            });
//                absorbTweens.Add(tw);
//                actuallyDestroyed++;
//            }
//        }

//        // 4) 사운드(이미 네 코드에 있는 로직 유지)
//        if (actuallyDestroyed > 0)
//        {
//            if (group.Count == 2)
//                SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeOnce);
//            else if (group.Count >= 3)
//                SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeCombo);
//        }

//        // 5) 최종 값 계산
//        int baseValue = centerBlock.value;
//        int mergedValue = baseValue * (1 << (group.Count - 1));
//        mergedValue = Mathf.Clamp(mergedValue, 2, 2048);

//        // 6) 흡수 트윈 끝나면 값 갱신 + 최종 팝 이펙트
//        //    흡수가 없으면 즉시 갱신
//        System.Action finish = () =>
//        {
//            finalMergeBlock.SetValue(mergedValue);
//            GameManager.Instance.AddScore(mergedValue);

//            // 최종 팝 이펙트
//            var finalEff = finalMergeRect.GetComponent<BlockMergeEffect>();
//            if (finalEff == null) finalEff = finalMergeRect.gameObject.AddComponent<BlockMergeEffect>();
//            finalEff.PlayMergeEffect();

//            // 연쇄 병합 준비
//            blocksToProcess.Enqueue(mergeTarget);
//        };

//        if (absorbTweens.Count > 0)
//        {
//            // 모든 흡수 트윈이 완료되면 finish 호출
//            int remain = absorbTweens.Count;
//            foreach (var tw in absorbTweens)
//                tw.OnComplete(() =>
//                {
//                    remain--;
//                    if (remain == 0) finish();
//                });
//        }
//        else
//        {
//            finish();
//        }

//        return true;
//    }


//    public void NotifyBlockSettled(Vector2Int settledPos)
//    {
//        blocksToProcess.Enqueue(settledPos);

//        if (!processingGrid)
//        {
//            if (processingCoroutine != null) StopCoroutine(processingCoroutine);
//            processingCoroutine = StartCoroutine(ProcessGridRoutine());
//        }
//    }
//}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int width = 6;
    public int height = 7;
    public RectTransform gridPanel; // 반드시 UI Panel
    public float cellSize = 1.0f; // 사용하지 않아도 됨
    public BlockSpawner blockSpawner;

    public RectTransform[,] gridBlocks; // 타입 중요!

    private bool processingGrid = false;
    private Coroutine processingCoroutine;

    private Queue<Vector2Int> blocksToProcess = new Queue<Vector2Int>();

    private void Awake()
    {
        gridBlocks = new RectTransform[width, height];
    }

    // UI 좌표(패널 기준) → 블록 칸 위치 반환 (Pivot이 (0.5,0.5) 가정)
    public Vector2 GetUIPosition(int x, int y)
    {
        float cellWidth = gridPanel.rect.width / width;
        float cellHeight = gridPanel.rect.height / height;
        float startX = -gridPanel.rect.width / 2f;
        float startY = -gridPanel.rect.height / 2f;

        float posX = startX + (x + 0.5f) * cellWidth;
        float posY = startY + (y + 0.5f) * cellHeight;
        return new Vector2(posX, posY);
    }

    // UI 패널 Local 좌표 → (x, y) 칸 변환
    public Vector2Int GetGridPosition(Vector2 uiLocalPos)
    {
        float cellWidth = gridPanel.rect.width / width;
        float cellHeight = gridPanel.rect.height / height;
        int x = Mathf.FloorToInt((uiLocalPos.x + gridPanel.rect.width / 2f) / cellWidth);
        int y = Mathf.FloorToInt((uiLocalPos.y + gridPanel.rect.height / 2f) / cellHeight);
        return new Vector2Int(x, y);
    }

    // 모든 블록이 정착했는지 확인
    bool AreAllBlocksSettled()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                RectTransform blockRect = gridBlocks[x, y];
                if (blockRect != null)
                {
                    BlockFall bf = blockRect.GetComponent<BlockFall>();
                    if (bf != null && bf.isFalling)
                        return false;
                }
            }
        }
        return true;
    }

    // 중력 적용
    public bool ApplyGravity()
    {
        bool gravityAppliedThisCall = false;
        for (int x = 0; x < width; x++)
        {
            int lowestEmptyY = 0;
            while (lowestEmptyY < height && gridBlocks[x, lowestEmptyY] != null)
                lowestEmptyY++;

            for (int y = lowestEmptyY + 1; y < height; y++)
            {
                RectTransform blockRect = gridBlocks[x, y];
                if (blockRect != null)
                {
                    BlockFall bf = blockRect.GetComponent<BlockFall>();
                    if (bf != null && !bf.isFalling)
                    {
                        gridBlocks[x, y] = null;
                        gridBlocks[x, lowestEmptyY] = blockRect;

                        bf.gridX = x;
                        bf.gridY = lowestEmptyY;
                        bf.isFalling = true;
                        gravityAppliedThisCall = true;

                        lowestEmptyY++;
                    }
                }
            }
        }
        return gravityAppliedThisCall;
    }

    // 인접한 같은 값 블록 찾기(재귀)
    public void FindConnectedBlocks(int x, int y, int value, List<Vector2Int> foundBlocks)
    {
        Vector2Int cur = new Vector2Int(x, y);
        if (foundBlocks.Contains(cur)) return;
        if (x < 0 || x >= width || y < 0 || y >= height) return;

        RectTransform curT = gridBlocks[x, y];
        if (curT == null) return;
        Block block = curT.GetComponent<Block>();
        if (block == null || block.value != value) return;

        foundBlocks.Add(cur);

        Vector2Int[] dirs = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        foreach (var dir in dirs)
            FindConnectedBlocks(x + dir.x, y + dir.y, value, foundBlocks);
    }

    IEnumerator ProcessGridRoutine()
    {
        processingGrid = true;
        while (true)
        {
            bool performedAction = false;

            // 1. 중력 적용
            bool gravityApplied = ApplyGravity();
            if (gravityApplied)
            {
                performedAction = true;
                yield return new WaitUntil(() => AreAllBlocksSettled());
                yield return new WaitForSeconds(0.08f);
            }

            // 2. 병합 단계
            int initialQueueCount = blocksToProcess.Count;
            for (int i = 0; i < initialQueueCount; i++)
            {
                Vector2Int currentBlockPos = blocksToProcess.Dequeue();
                if (MergeOneGroup(currentBlockPos))
                {
                    performedAction = true;
                    yield return new WaitForSeconds(0.25f);
                    gravityApplied = true;
                }
            }

            if (!performedAction && blocksToProcess.Count == 0)
                break;
        }
        processingGrid = false;
        blockSpawner?.OnBlockSettled();
    }

    bool MergeOneGroup(Vector2Int blockToProcessPos)
    {
        if (blockToProcessPos.x < 0 || blockToProcessPos.x >= width ||
            blockToProcessPos.y < 0 || blockToProcessPos.y >= height)
            return false;

        RectTransform centerRect = gridBlocks[blockToProcessPos.x, blockToProcessPos.y];
        if (centerRect == null) return false;
        Block centerBlock = centerRect.GetComponent<Block>();
        if (centerBlock == null) return false;

        if (centerBlock.value == 2048)
        {
            return false;
        }

        List<Vector2Int> group = new List<Vector2Int>();
        FindConnectedBlocks(blockToProcessPos.x, blockToProcessPos.y, centerBlock.value, group);

        if (group.Count < 2) return false;

        // 병합 대상(가장 y가 낮은)
        Vector2Int mergeTarget = group[0];
        foreach (var pos in group)
        {
            if (pos.y < mergeTarget.y)
                mergeTarget = pos;
        }

        // 타겟 외 모두 제거 (소리용 카운트)
        int destroyed = 0;
        foreach (var pos in group)
        {
            if (pos == mergeTarget) continue;
            var t = gridBlocks[pos.x, pos.y];
            if (t != null)
            {
                Destroy(t.gameObject);
                gridBlocks[pos.x, pos.y] = null;
                destroyed++;
            }
        }

        // 소리
        if (destroyed > 0)
        {
            if (group.Count == 2)
                SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeOnce);
            else if (group.Count >= 3)
                SoundManager.Instance.PlayGameSound(SoundManager.Instance.mergeCombo);
        }

        // 값 갱신 및 점수
        RectTransform finalMergeRect = gridBlocks[mergeTarget.x, mergeTarget.y];
        Block finalMergeBlock = finalMergeRect.GetComponent<Block>();

        int baseValue = centerBlock.value;
        int mergedValue = baseValue * (1 << (group.Count - 1));
        mergedValue = Mathf.Clamp(mergedValue, 2, 2048);

        // 값 갱신 및 점수
        finalMergeBlock.SetValue(mergedValue);
        GameManager.Instance.AddScore(mergedValue);

        // 파티클 이펙트 스폰
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.SpawnMergeEffectAt(EffectManager.Instance.blockMergeFx, finalMergeRect, finalMergeBlock.image.color);
        }

        // 연쇄 병합 큐 추가
        blocksToProcess.Enqueue(mergeTarget);
        return true;
    }

    public void NotifyBlockSettled(Vector2Int settledPos)
    {
        blocksToProcess.Enqueue(settledPos);

        if (!processingGrid)
        {
            if (processingCoroutine != null) StopCoroutine(processingCoroutine);
            processingCoroutine = StartCoroutine(ProcessGridRoutine());
        }
    }

    public bool RemoveTopRowAndCollapse(bool playEffects = true)
    {
        int topY = height - 1;
        bool anyRemoved = false;

        for (int x = 0; x < width; x++)
        {
            RectTransform rect = gridBlocks[x, topY];
            if (rect == null) continue;

            // 이펙트/사운드 (선택)
            if (playEffects && EffectManager.Instance != null)
            {
                var b = rect.GetComponent<Block>();
                var col = (b != null && b.image != null) ? b.image.color : Color.white;
                EffectManager.Instance.SpawnMergeEffectAt(EffectManager.Instance.hammerFx, rect, col);
            }

            Destroy(rect.gameObject);
            gridBlocks[x, topY] = null;
            anyRemoved = true;
        }

        if (anyRemoved)
        {
            // 아래로 내려가야 할 애들 낙하 시작 (BlockFall이 isFalling=true가 되며 Update에서 내려감)
            ApplyGravity();
        }

        return anyRemoved;
    }

}
