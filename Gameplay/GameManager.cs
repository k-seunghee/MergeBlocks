using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public int bestScore = 0; // 추가 
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    public TextMeshProUGUI newText;

    public bool isGameOver = false; // 상태 변수 추가 
    public GameObject gameOverPanel;

    public Button returnMain;

    public Button temporaryStopBtn;
    public GameObject temporaryStopPanel;
    public Button closeBtn;
    public Button newGameBtn;

    public Button useSingleBlockRemove;
    public Button useSameValueBlockRemove;
    public bool singleBlockRemoveMode;
    public bool sameValueBlockRemoveMode;
    public GameObject useItemPanel;
    public Button cancelUseItem;
    public GameObject noticePanel;

    public List<Item> items = new List<Item>();
    public Item item;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            if (!SecurePrefs.HasKey("BestScore") && PlayerPrefs.HasKey("BestScore"))
            {
                int old = PlayerPrefs.GetInt("BestScore", 0);
                SecurePrefs.SetInt("BestScore", old);
                PlayerPrefs.DeleteKey("BestScore");
                PlayerPrefs.Save();
            }
            bestScore = SecurePrefs.GetInt("BestScore", 0);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        newText.gameObject.SetActive(false);

        if (returnMain == null)
        {
            Debug.LogError("returnMain 버튼이 할당되어 있지 않습니다!");
        }
        else
        {
            returnMain.onClick.RemoveAllListeners();
            returnMain.onClick.AddListener(() => {
                if (ChangeSceneManager.Instance != null)
                {
                    SoundManager.Instance.PlayBGMSound();
                    ChangeSceneManager.Instance.MainLoad();
                }
                else
                {
                    Debug.LogError("ChangeSceneManager.Instance가 null!");
                }
            });
        }

        useSingleBlockRemove.onClick.AddListener(() => 
        UseItem(Item.ItemType.SingleBlockRemove)); 
        useSameValueBlockRemove.onClick.AddListener(() =>
        UseItem(Item.ItemType.SameValueBlockRemove));

        if (newGameBtn != null)
        {
            newGameBtn.onClick.RemoveAllListeners();
            newGameBtn.onClick.AddListener(OnClickNewGame);
        }

        UpdateScoreUI();
    }

    public void AddScore(int value) 
    { 
        score += value; 
        if (scoreText != null) scoreText.text = score.ToString(); 
        if (score > bestScore) 
        { 
            bestScore = score;
            //PlayerPrefs.SetInt("BestScore", bestScore); 
            //PlayerPrefs.Save(); 
            SecurePrefs.SetInt("BestScore", bestScore);
            newText.gameObject.SetActive(true); 
        }
        
        UpdateScoreUI(); 
    }

    void UpdateScoreUI() 
    { 
        if (scoreText != null) 
            scoreText.text = score.ToString(); 
        if (bestScoreText != null) 
            bestScoreText.text = bestScore.ToString(); 
    }

    public void ActiveTemporaryStopPanel() 
    { 
        SoundManager.Instance.PlayButtonSound(); 
        BlockSpawner.Instance.canSpawn = false; 
        temporaryStopPanel.SetActive(true); 
    }

    public void DeactiveTemporaryStopPanel() 
    { 
        SoundManager.Instance.PlayButtonSound(); 
        BlockSpawner.Instance.canSpawn = true; 
        temporaryStopPanel.SetActive(false); 
    }

    private void OnClickNewGame() 
    { 
        if (CurrencyManager.Instance.UseTicket(1)) 
        { 
            SoundManager.Instance.PlayButtonSound(); 
            // 아이템 모드/스폰 상태 초기화(안전)
            singleBlockRemoveMode = false; 
            sameValueBlockRemoveMode = false; 

            if (BlockSpawner.Instance != null) 
            { 
                BlockSpawner.Instance.useItemMode = false;
                BlockSpawner.Instance.canSpawn = true; 
            }
            
            // 저장들 제거 → 다음 씬 로드시 어떤 로드도 일어나지 않도록
            GameSaveManager.Instance.ClearTempData(); // 임시(씬 간) 데이터 제거
            GameSaveManager.Instance.ClearSavedGame(); // 영구(PlayerPrefs) 저장 제거 
            
            // 깔끔하게 InGame 씬 재시작
            ChangeSceneManager.Instance.RestartInGameFresh(); 
        } 
        else 
        { 
            ShowNotice(); 
        } 
    } 
    
    public void GameOver() 
    { 
        if (isGameOver) return; 

        isGameOver = true; 

        GameSaveManager.Instance.ClearSavedGame(); 
        
        // 최고 점수 갱신 로직
        if (score > bestScore) 
        { 
            newText.gameObject.SetActive(true); 
            bestScore = score;
            //PlayerPrefs.SetInt("BestScore", bestScore); 
            //PlayerPrefs.Save(); 
            SecurePrefs.SetInt("BestScore", bestScore);
        } 
        
        UpdateScoreUI(); 

        if (gameOverPanel != null) gameOverPanel.SetActive(true); 
        
        SoundManager.Instance.PlayGameSound(SoundManager.Instance.gameOver); 
    }
    
    private void UseItem(Item.ItemType itemType) 
    { 
        SoundManager.Instance.PlayButtonSound();
        
        // 아이템의 개수를 먼저 확인
        if (itemType == Item.ItemType.SingleBlockRemove && ItemManager.Instance.GetSingleBlockRemoveCount() > 0) 
        { 
            // 아이템 사용 가능
            if (ItemManager.Instance.UseItem(Item.ItemType.SingleBlockRemove)) 
            { 
                item = items[0]; 
                singleBlockRemoveMode = true; 
                sameValueBlockRemoveMode = false; 
                BlockSpawner.Instance.useItemMode = true; 
                BlockSpawner.Instance.canSpawn = false; 
                useItemPanel.SetActive(true); 
            } 
            else 
            { 
                ShowNotice(); 

                BlockSpawner.Instance.useItemMode = false; 
                BlockSpawner.Instance.canSpawn = true; 
                useItemPanel.SetActive(false); 
            } 
        } 
        else if (itemType == Item.ItemType.SameValueBlockRemove && ItemManager.Instance.GetSameValueBlockRemoveCount() > 0) 
        { 
            // 아이템 사용 가능
            if (ItemManager.Instance.UseItem(Item.ItemType.SameValueBlockRemove)) 
            { 
                item = items[1]; 
                sameValueBlockRemoveMode = true; 
                singleBlockRemoveMode = false; 
                BlockSpawner.Instance.useItemMode = true; 
                BlockSpawner.Instance.canSpawn = false; 
                useItemPanel.SetActive(true); 
            } 
            else 
            { 
                ShowNotice(); 
                BlockSpawner.Instance.useItemMode = false; 
                BlockSpawner.Instance.canSpawn = true; 
                useItemPanel.SetActive(false); 
            } 
        } 
        else 
        {
            // 아이템 개수가 0일 경우, 경고 메시지나 아무 동작을 하지 않도록 처리
            ShowNotice(); 
            BlockSpawner.Instance.useItemMode = false; 
            BlockSpawner.Instance.canSpawn = true; 
            useItemPanel.SetActive(false); 
        } 
    } 
    
    public void CancelUseItem() 
    { 
        SoundManager.Instance.PlayButtonSound(); 
        
        if (item != null) item.AddCount(1); 

        sameValueBlockRemoveMode = false; 
        singleBlockRemoveMode = false; 

        BlockSpawner.Instance.useItemMode = false; 
        BlockSpawner.Instance.canSpawn = true; 

        useItemPanel.SetActive(false); 
    
        ItemManager.Instance.UpdateItemUI(); 
    } 
    
    public void ShowNotice() 
    { 
        StartCoroutine(NoticePanel()); 
    } 
    
    IEnumerator NoticePanel() 
    { 
        SoundManager.Instance.PlayGameSound(SoundManager.Instance.error); 
       
        noticePanel.SetActive(true); 
        yield return new WaitForSeconds(0.5f); 
        noticePanel.SetActive(false); 
    } 
    
    public void RefreshScoreUI() 
    { 
        if (scoreText != null) scoreText.text = score.ToString(); 
        if (bestScoreText != null) bestScoreText.text = bestScore.ToString(); 
    } 
}