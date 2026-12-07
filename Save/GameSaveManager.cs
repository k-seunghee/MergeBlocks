using System.Collections.Generic;
using UnityEngine;
using System;
using System.Collections;
using System.IO;

[System.Serializable] 
public class GameSaveData 
{ 
    public List<BlockData> blocksData; 
    public int nextValue; 
    public int score; 
}

[System.Serializable] 
public class BlockData 
{ 
    public int value; 
    public int gridX; 
    public int gridY; 
    public bool isFalling; 
}

public class GameSaveManager : MonoBehaviour 
{ 
    public static GameSaveManager Instance; 

    public GameObject blockPrefab;

    public List<BlockData> blocksDataTemp = new List<BlockData>(); 
    public int savedNextValueTemp = -1; 
    public int scoreTemp = 0; 

    private void Awake() 
    { 
        if (Instance == null) 
        { 
            Instance = this; DontDestroyOnLoad(gameObject); 
        } 
        else 
        { 
            Destroy(gameObject); 
        } 
    } 

    public void SaveGame() { 
        // 1. 현재 게임 상태를 GameSaveData 객체에 저장
        GameSaveData data = new GameSaveData(); 
        data.blocksData = new List<BlockData>(); 

        bool savedFromScene = false; 
        bool savedFromTemp = false; 
        
        // 1) InGame 씬이 살아있다면: 실제 보드에서 수집
        if (BlockSpawner.Instance != null && BlockSpawner.Instance.gridPanel != null) 
        { 
            foreach (Transform child in BlockSpawner.Instance.gridPanel) 
            { 
                Block blockComponent = child.GetComponent<Block>(); 
                BlockFall blockFallComponent = child.GetComponent<BlockFall>(); 
                if (blockComponent != null && blockFallComponent != null) 
                { 
                    BlockData blockData = new BlockData 
                    { 
                        value = blockComponent.value, 
                        gridX = blockFallComponent.gridX, 
                        gridY = blockFallComponent.gridY, 
                        isFalling = blockFallComponent.isFalling 
                    }; 
                    data.blocksData.Add(blockData); 
                } 
            } 
            
            // 보드에 블록이 하나라도 있으면 씬 기반 저장
            if (data.blocksData.Count > 0) 
            { 
                data.nextValue = BlockSpawner.Instance.GetNextValue(); 
                data.score = (GameManager.Instance != null) ? GameManager.Instance.score : 0; 
                savedFromScene = true; 
            } 
        } 
        
        // 2) Main 씬 등에서: 임시 저장본이 있으면 그것으로 저장
        if (!savedFromScene && blocksDataTemp != null && blocksDataTemp.Count > 0) 
        { 
            // 딥 카피(혹시 모를 참조 이슈 방지)
            foreach (var b in blocksDataTemp) 
            { 
                data.blocksData.Add(new BlockData 
                { 
                    value = b.value, 
                    gridX = b.gridX, 
                    gridY = b.gridY, 
                    isFalling = b.isFalling 
                }); 
            } 
            
            data.nextValue = (savedNextValueTemp != -1) ? savedNextValueTemp : data.blocksData.Count > 0 ? 2 : -1; // 혹시 -1이면 최소 안전값

            data.score = scoreTemp; 
            savedFromTemp = true; 
        } 
        
        // 3) 둘 다 없으면: 기존 세이브를 덮어쓰지 않음(그냥 반환)
        if (!savedFromScene && !savedFromTemp) 
        { 
            // Debug.Log("세이브할 데이터가 없어 저장을 스킵합니다(기존 세이브 보존).");
            return; 
        }

        // 실제 저장
        // string json = JsonUtility.ToJson(data); 
        //PlayerPrefs.SetString("GameSaveData", json); 
        //PlayerPrefs.Save(); 
        string json = JsonUtility.ToJson(data);
        SecurePrefs.SetString("GameSaveData", json);
    } 
    
    public void LoadGame() 
    {
        //if (PlayerPrefs.HasKey("GameSaveData")) 
        //{ 
        //    string json = PlayerPrefs.GetString("GameSaveData"); 
        //    GameSaveData data = JsonUtility.FromJson<GameSaveData>(json); 

        //    // 불러온 blocksData가 null이 아닐 경우에만 할당합니다.
        //    if (data.blocksData != null) 
        //    { 
        //        blocksDataTemp = data.blocksData; 
        //    } 
        //    else 
        //    { 
        //        blocksDataTemp.Clear(); // 데이터가 없으면 비워둡니다.
        //    } 

        //    savedNextValueTemp = data.nextValue; 
        //    scoreTemp = data.score; 

        //    //Debug.Log("게임 데이터가 로컬에서 성공적으로 불러와졌습니다.");
        //} 
        if (SecurePrefs.HasKey("GameSaveData"))
        {
            string json = SecurePrefs.GetString("GameSaveData", null);
            if (!string.IsNullOrEmpty(json))
            {
                try
                {
                    GameSaveData data = JsonUtility.FromJson<GameSaveData>(json);
                    if (data != null)
                    {
                        if (data.blocksData != null)
                            blocksDataTemp = data.blocksData;
                        else
                            blocksDataTemp.Clear();

                        savedNextValueTemp = data.nextValue;
                        scoreTemp = data.score;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("GameSaveManager.LoadGame : 복원 중 예외 발생 - 데이터 무결성 또는 포맷 오류: " + ex.Message);
                    // 변조 혹은 포맷 변경 의심 -> 초기화
                    ClearTempData();
                    SecurePrefs.DeleteKey("GameSaveData");
                    return;
                }
            }
        }
        else 
        { 
            //Debug.Log("로컬에 저장된 게임 데이터가 없습니다.");
            ClearTempData(); 
        } 
    } 
    
    // 씬 전환 시 사용되는 임시 저장/불러오기 함수
    public void SaveGameState() 
    { 
        blocksDataTemp.Clear(); 
        if (BlockSpawner.Instance != null && BlockSpawner.Instance.gridPanel != null) 
        { 
            for (int i = 0; i < BlockSpawner.Instance.gridPanel.childCount; i++) 
            { 
                Transform child = BlockSpawner.Instance.gridPanel.GetChild(i); 
                Block blockComponent = child.GetComponent<Block>(); 
                BlockFall blockFallComponent = child.GetComponent<BlockFall>(); 
                if (blockComponent != null && blockFallComponent != null) 
                { 
                    BlockData data = new BlockData 
                    { 
                        value = blockComponent.value, 
                        gridX = blockFallComponent.gridX, 
                        gridY = blockFallComponent.gridY, 
                        isFalling = blockFallComponent.isFalling 
                    }; 
                    blocksDataTemp.Add(data); 
                } 
            } 
        } 
        
        if (BlockSpawner.Instance != null) 
        { 
            savedNextValueTemp = BlockSpawner.Instance.GetNextValue(); 
        } 
        else 
        { 
            savedNextValueTemp = -1; 
        } 
        
        if (GameManager.Instance != null) 
        { 
            scoreTemp = GameManager.Instance.score; 
        } 
        else 
        { 
            scoreTemp = 0; 
        } 
    } 
    
    public void LoadGameState() 
    { 
        if (blocksDataTemp == null || blocksDataTemp.Count == 0) 
        { 
            Debug.Log("저장된 임시 게임 상태가 없습니다. 새로운 게임을 시작합니다."); 
            return; 
        } 
        if (BlockSpawner.Instance == null || BlockSpawner.Instance.gridManager == null) 
        { 
            Debug.LogError("BlockSpawner.Instance 또는 GridManager가 아직 준비되지 않았습니다!"); 
            return; 
        } 
        
        // 0) 기존 UI 정리
        if (BlockSpawner.Instance.gridPanel != null) 
        { 
            foreach (Transform child in BlockSpawner.Instance.gridPanel) 
                GameObject.Destroy(child.gameObject); 
        } 
        GridManager gridManager = BlockSpawner.Instance.gridManager; 
        if (gridManager.gridBlocks != null) 
        { 
            for (int x = 0; x < gridManager.width; x++) 
                for (int y = 0; y < gridManager.height; y++) 
                    gridManager.gridBlocks[x, y] = null; 
        } 
        
        // 1) 블록 생성 & "정지 상태"로 배치 (여기서 isFalling 절대 켜지 않기)
        for (int i = 0; i < blocksDataTemp.Count; i++) 
        { 
            BlockData data = blocksDataTemp[i]; 
            if (data.gridX < 0 || data.gridX >= gridManager.width || data.gridY < 0 || data.gridY >= gridManager.height) 
            { 
                Debug.LogWarning($"무효 좌표 (x:{data.gridX}, y:{data.gridY}) → 스킵"); 
                continue; 
            } 
            
            GameObject blockGO = GameObject.Instantiate(blockPrefab, BlockSpawner.Instance.gridPanel); 
            Block block = blockGO.GetComponent<Block>(); 
            RectTransform blockRect = blockGO.GetComponent<RectTransform>(); 
            
            // BlockFall 보장
            BlockFall fall = blockGO.GetComponent<BlockFall>(); 
            if (fall == null) fall = blockGO.AddComponent<BlockFall>(); 
            
            block.SetValue(data.value); 
            
            fall.gridX = data.gridX; 
            fall.gridY = data.gridY; 
            fall.gridManager = gridManager; 

            fall.isFalling = false; // 로드시 무조건 False로 고정 (중요) 
            // fall.movedAtLeastOneCell = false; // (이 필드 추가했다면 함께 초기화)
            
            gridManager.gridBlocks[data.gridX, data.gridY] = blockRect; 
            blockRect.anchoredPosition = gridManager.GetUIPosition(data.gridX, data.gridY); 
            
            if (block.button != null) block.button.interactable = false; 
        } 
        
        // 2) 다음값/점수 복구
        BlockSpawner.Instance.SetNextValue(savedNextValueTemp); 
        BlockSpawner.Instance.PreparePreview(); 
        GameManager.Instance.score = scoreTemp; 

        StartCoroutine(RefreshScoreNextFrame()); 
        
        
        // 3) 한 프레임 뒤에 "실제로 떨어질 수 있는 블록만" 낙하 시작
        StartCoroutine(StartGravityIfNeeded(gridManager)); 
        
        // 4) 임시값 초기화
        blocksDataTemp.Clear(); 
        savedNextValueTemp = -1; 
        scoreTemp = 0; 
    } 
    
    private IEnumerator RefreshScoreNextFrame() 
    {
        yield return null; // UI 초기화 한 프레임 대기
        if (GameManager.Instance != null) 
            GameManager.Instance.RefreshScoreUI(); 
    } 
    
    private IEnumerator StartGravityIfNeeded(GridManager grid) 
    { 
        // 레이아웃/Anchors 안정화 대기
        yield return null; 
        
        for (int x = 0; x < grid.width; x++) 
        { 
            for (int y = 0; y < grid.height; y++) 
            { 
                var rt = grid.gridBlocks[x, y]; 
                if (rt == null) continue; 
                
                var fall = rt.GetComponent<BlockFall>(); 
                if (fall == null) continue; 
                
                // 아래가 비어 있으면 "그때만" 낙하 시작
                if (y > 0 && grid.gridBlocks[x, y - 1] == null) 
                { 
                    // BlockFall에 StartFalling() 만들었으면 그걸 쓰세요.
                    fall.isFalling = true; 
                    // fall.StartFalling();
                } 
                else 
                { 
                    // 이미 정착 상태면 소리 없이 처리만 진행되도록 알림
                    grid.NotifyBlockSettled(new Vector2Int(x, y)); 
                } 
            } 
        } 
    } 
    
    public void ClearTempData() 
    { 
        blocksDataTemp.Clear(); 
        savedNextValueTemp = -1; 
        scoreTemp = 0; 
    } 
    
    public bool HasSavedGame() 
    {
        //return PlayerPrefs.HasKey("GameSaveData"); 
        return SecurePrefs.HasKey("GameSaveData");
    } 
    
    public void ClearSavedGame() 
    {
        //PlayerPrefs.DeleteKey("GameSaveData"); 
        //PlayerPrefs.Save(); 
        //Debug.Log("로컬 저장 데이터가 삭제되었습니다.");
        SecurePrefs.DeleteKey("GameSaveData");
    } 
}