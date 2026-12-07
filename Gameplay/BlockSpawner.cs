//using UnityEngine;

//public class BlockSpawner : MonoBehaviour
//{
//    public static BlockSpawner Instance;

//    public GameObject blockPrefab;
//    public GridManager gridManager;
//    public RectTransform gridPanel; 
//    public RectTransform previewPosition;

//    public bool canSpawn = false;
//    public bool useItemMode = false;
//    private int nextValue;
//    private GameObject previewBlock;

//    private void Awake()
//    {
//        Instance = this;
//    }

//    void Start()
//    {
//        canSpawn = true;

//        GameManager.Instance.useSingleBlockRemove.onClick.AddListener(OnUseItemClicked);
//        GameManager.Instance.useSameValueBlockRemove.onClick.AddListener(OnUseItemClicked);

//        if (nextValue == 0)
//        {
//            GenerateNextBlock();
//        }
//        PreparePreview();
//    }

//    void Update()
//    {
//        if (useItemMode || !canSpawn || GameManager.Instance.isGameOver || HudManager.Instance.uiActive) return;

//        if (Input.GetMouseButtonDown(0))
//        {
//            // 마우스 클릭이 gridPanel 내부인지 확인
//            if (!RectTransformUtility.RectangleContainsScreenPoint(gridPanel, Input.mousePosition, null))
//                return; // 바깥이면 무시

//            Vector2 mousePos;
//            RectTransformUtility.ScreenPointToLocalPointInRectangle(
//                gridPanel, Input.mousePosition, null, out mousePos);

//            Vector2Int gridPos = gridManager.GetGridPosition(mousePos);
//            int spawnX = Mathf.Clamp(gridPos.x, 0, gridManager.width - 1);
//            int spawnY = gridManager.height - 1;

//            if (gridManager.gridBlocks[spawnX, spawnY] != null)
//            {
//                GameManager.Instance.GameOver();
//                return;
//            }

//            canSpawn = false;
//            SpawnBlockAt(spawnX, spawnY, nextValue);
//            GenerateNextBlock();
//            PreparePreview();
//        }
//    }

//    void SpawnBlockAt(int x, int y, int value)
//    {
//        GameObject blockGO = Instantiate(blockPrefab, gridPanel);
//        RectTransform blockRect = blockGO.GetComponent<RectTransform>();
//        blockRect.anchoredPosition = gridManager.GetUIPosition(x, y);

//        Block block = blockGO.GetComponent<Block>();
//        block.SetValue(value);

//        BlockFall fall = blockGO.AddComponent<BlockFall>();
//        fall.gridX = x;
//        fall.gridY = y;
//        fall.gridManager = gridManager;

//        gridManager.gridBlocks[x, y] = blockRect;

//        if (block.button != null)
//            block.button.interactable = false;
//    }

//    void GenerateNextBlock()
//    {
//        int[] possibleValues = { 2, 4, 8, 16, 32, 64 };
//        nextValue = possibleValues[Random.Range(0, possibleValues.Length)];

//        PreparePreview();
//    }

//    public int GetNextValue()
//    {
//        return nextValue;
//    }

//    public void SetNextValue(int value)
//    {
//        // 값이 유효한지 확인
//        if (value > 0)
//        {
//            nextValue = value;
//        }
//        else
//        {
//            // 저장된 값이 없으면 새로운 값 생성
//            int[] possibleValues = { 2, 4, 8, 16, 32, 64 };
//            nextValue = possibleValues[Random.Range(0, possibleValues.Length)];
//        }
//    }

//    public void PreparePreview()
//    {
//        if (previewBlock != null)
//            Destroy(previewBlock);

//        previewBlock = Instantiate(blockPrefab, previewPosition);
//        previewBlock.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
//        Block block = previewBlock.GetComponent<Block>();
//        block.SetValue(nextValue);
//    }

//    public void OnBlockSettled()
//    {
//        canSpawn = true;
//    }

//    // useItem 버튼 눌렀을 때 호출
//    void OnUseItemClicked()
//    {
//        SoundManager.Instance.PlayButtonSound();

//        for (int x = 0; x < gridManager.width; x++)
//        {
//            for (int y = 0; y < gridManager.height; y++)
//            {
//                RectTransform rect = gridManager.gridBlocks[x, y];
//                if (rect == null) continue;

//                Block block = rect.GetComponent<Block>();
//                if (block != null && block.button != null)
//                {
//                    block.button.interactable = true;
//                }
//            }
//        }
//    }

//    // 블록이 클릭되었을 때 호출
//    public void RemoveSingleBlock(Block block)
//    {
//        if (!useItemMode) return;

//        SoundManager.Instance.PlayGameSound(SoundManager.Instance.hammerUse);

//        // 블록 제거
//        Vector2 anchoredPos = block.GetComponent<RectTransform>().anchoredPosition;
//        Vector2Int gridPos = gridManager.GetGridPosition(anchoredPos);
//        gridManager.gridBlocks[gridPos.x, gridPos.y] = null;
//        Destroy(block.gameObject);

//        // 블록 버튼 비활성화
//        for (int x = 0; x < gridManager.width; x++)
//        {
//            for (int y = 0; y < gridManager.height; y++)
//            {
//                RectTransform blockRect = gridManager.gridBlocks[x, y];
//                if (blockRect == null) continue;

//                Block block_ = blockRect.GetComponent<Block>();
//                if (block_ != null && block_.button != null)
//                {
//                    block_.button.interactable = false;
//                }
//            }
//        }

//        // 중력 적용
//        gridManager.ApplyGravity();

//        // 아이템 모드 해제
//        useItemMode = false;
//        canSpawn = true;
//        GameManager.Instance.useItemPanel.SetActive(false);
//    }

//    public void RemoveSameValueBlocks(Block block)
//    {
//        if (!useItemMode) return;

//        SoundManager.Instance.PlayGameSound(SoundManager.Instance.bombUse);

//        // 현재 gridBlocks에서 동일한 값 블록을 찾아 삭제
//        for (int x = 0; x < gridManager.width; x++)
//        {
//            for (int y = 0; y < gridManager.height; y++)
//            {
//                RectTransform blockRect = gridManager.gridBlocks[x, y];
//                if (blockRect != null)
//                {
//                    Block block_ = blockRect.GetComponent<Block>();
//                    if (block_ != null && block_.value == block.value)
//                    {
//                        gridManager.gridBlocks[x, y] = null;
//                        Destroy(blockRect.gameObject);
//                    }
//                }
//            }
//        }

//        // Gravity 적용
//        gridManager.ApplyGravity();

//        // 아이템 모드 해제
//        useItemMode = false;
//        canSpawn = true;
//        GameManager.Instance.useItemPanel.SetActive(false);
//    }
//}

using UnityEngine;

public class BlockSpawner : MonoBehaviour
{
    public static BlockSpawner Instance;

    public GameObject blockPrefab;
    public GridManager gridManager;
    public RectTransform gridPanel;
    public RectTransform previewPosition;

    public bool canSpawn = false;
    public bool useItemMode = false;
    private int nextValue;
    private GameObject previewBlock;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        canSpawn = true;

        GameManager.Instance.useSingleBlockRemove.onClick.AddListener(OnUseItemClicked);
        GameManager.Instance.useSameValueBlockRemove.onClick.AddListener(OnUseItemClicked);

        if (nextValue == 0)
        {
            GenerateNextBlock();
        }
        PreparePreview();
    }

    void Update()
    {
        if (useItemMode || !canSpawn || GameManager.Instance.isGameOver || HudManager.Instance.uiActive) return;

        if (Input.GetMouseButtonDown(0))
        {

            // 마우스 클릭이 gridPanel 내부인지 확인
            if (!RectTransformUtility.RectangleContainsScreenPoint(gridPanel, Input.mousePosition, Camera.main))
                return; // 바깥이면 무시

            Vector2 mousePos;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                gridPanel, Input.mousePosition, Camera.main, out mousePos);

            Vector2Int gridPos = gridManager.GetGridPosition(mousePos);
            int spawnX = Mathf.Clamp(gridPos.x, 0, gridManager.width - 1);
            int spawnY = gridManager.height - 1;

            if (gridManager.gridBlocks[spawnX, spawnY] != null)
            {
                GameManager.Instance.GameOver();
                return;
            }

            canSpawn = false;
            SpawnBlockAt(spawnX, spawnY, nextValue);
            GenerateNextBlock();
            PreparePreview();
        }
    }

    void SpawnBlockAt(int x, int y, int value)
    {
        GameObject blockGO = Instantiate(blockPrefab, gridPanel);
        RectTransform blockRect = blockGO.GetComponent<RectTransform>();
        blockRect.anchoredPosition = gridManager.GetUIPosition(x, y);

        Block block = blockGO.GetComponent<Block>();
        block.SetValue(value);

        BlockFall fall = blockGO.AddComponent<BlockFall>();
        fall.gridX = x;
        fall.gridY = y;
        fall.gridManager = gridManager;

        gridManager.gridBlocks[x, y] = blockRect;

        if (block.button != null)
            block.button.interactable = false;
    }

    void GenerateNextBlock()
    {
        int[] possibleValues = { 2, 4, 8, 16, 32, 64 };
        nextValue = possibleValues[Random.Range(0, possibleValues.Length)];
        PreparePreview();
    }

    public int GetNextValue() => nextValue;

    public void SetNextValue(int value)
    {
        if (value > 0) nextValue = value;
        else
        {
            int[] possibleValues = { 2, 4, 8, 16, 32, 64 };
            nextValue = possibleValues[Random.Range(0, possibleValues.Length)];
        }
    }

    public void PreparePreview()
    {
        if (previewBlock != null)
            Destroy(previewBlock);

        previewBlock = Instantiate(blockPrefab, previewPosition);
        previewBlock.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        Block block = previewBlock.GetComponent<Block>();
        block.SetValue(nextValue);
    }

    public void OnBlockSettled()
    {
        canSpawn = true;
    }

    // useItem 버튼 눌렀을 때 호출
    void OnUseItemClicked()
    {
        SoundManager.Instance.PlayButtonSound();

        for (int x = 0; x < gridManager.width; x++)
        {
            for (int y = 0; y < gridManager.height; y++)
            {
                RectTransform rect = gridManager.gridBlocks[x, y];
                if (rect == null) continue;

                Block block = rect.GetComponent<Block>();
                if (block != null && block.button != null)
                {
                    block.button.interactable = true;
                }
            }
        }
    }

    // 블록이 클릭되었을 때 호출
    public void RemoveSingleBlock(Block block)
    {
        if (!useItemMode) return;

        SoundManager.Instance.PlayGameSound(SoundManager.Instance.hammerUse);

        Vector2 anchoredPos = block.GetComponent<RectTransform>().anchoredPosition;
        Vector2Int gridPos = gridManager.GetGridPosition(anchoredPos);

        EffectManager.Instance.SpawnMergeEffectAt(EffectManager.Instance.hammerFx, gridManager.gridBlocks[gridPos.x, gridPos.y], block.image.color);
        gridManager.gridBlocks[gridPos.x, gridPos.y] = null;
        
        Destroy(block.gameObject);

        // 버튼 비활성화
        for (int x = 0; x < gridManager.width; x++)
        {
            for (int y = 0; y < gridManager.height; y++)
            {
                RectTransform blockRect = gridManager.gridBlocks[x, y];
                if (blockRect == null) continue;

                Block block_ = blockRect.GetComponent<Block>();
                if (block_ != null && block_.button != null)
                    block_.button.interactable = false;
            }
        }

        gridManager.ApplyGravity();

        useItemMode = false;
        canSpawn = true;
        GameManager.Instance.useItemPanel.SetActive(false);
    }

    public void RemoveSameValueBlocks(Block block)
    {
        if (!useItemMode) return;

        SoundManager.Instance.PlayGameSound(SoundManager.Instance.bombUse);

        for (int x = 0; x < gridManager.width; x++)
        {
            for (int y = 0; y < gridManager.height; y++)
            {
                RectTransform blockRect = gridManager.gridBlocks[x, y];
                if (blockRect != null)
                {
                    Block block_ = blockRect.GetComponent<Block>();
                    if (block_ != null && block_.value == block.value)
                    {
                        EffectManager.Instance.SpawnMergeEffectAt(EffectManager.Instance.boombFx, gridManager.gridBlocks[x, y], block_.image.color);
                        
                        gridManager.gridBlocks[x, y] = null;
                        Destroy(blockRect.gameObject);
                    }
                }
            }
        }

        gridManager.ApplyGravity();

        useItemMode = false;
        canSpawn = true;
        GameManager.Instance.useItemPanel.SetActive(false);
    }
}
