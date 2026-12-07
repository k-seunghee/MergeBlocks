using System.Collections.Generic;
using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("UI")]
    public TextMeshProUGUI score;
    public Transform content;          // 보상들이 붙을 부모
    public GameObject rewardPrefab;    // 아이콘+카운트 프리팹 (RewardEntryUI 필요)

    public Button keepGoingBtn;
    public Button exitBtn;

    [Header("Economy")]
    public Coin coin;                  // 코인 ScriptableObject
    public Coin dia;
    [Tooltip("코인 보상 최소/최대 (포함 범위)")]
    public Vector2Int coinRewardRange = new Vector2Int(100, 500);

    [Header("Item Rewards")]
    [Tooltip("각 아이템별 드랍 확률과 갯수 범위 설정")]
    public List<ItemRewardRule> itemRewards = new List<ItemRewardRule>();

    private bool rewardsGenerated = false;

    private void Start()
    {
        score.text = GameManager.Instance.score.ToString();

        keepGoingBtn.onClick.RemoveAllListeners();
        keepGoingBtn.onClick.AddListener(OnClickKeepGoing);
        exitBtn.onClick.AddListener(ChangeSceneManager.Instance.MainLoad);
    }

    private void OnEnable()
    {
        // GameOver 화면이 뜰 때 한 번만 보상 생성
        if (!rewardsGenerated)
        {
            GenerateRewards();
            rewardsGenerated = true;
        }
    }

    private void OnClickKeepGoing()
    {
        // 다이아 사용 성공한 경우만 진행 (반환형 bool 가정)
        if (CurrencyManager.Instance != null && CurrencyManager.Instance.UseDia(1))
        {
            // GridManager 찾기 (BlockSpawner에 레퍼런스가 이미 있음)
            GridManager gm = (BlockSpawner.Instance != null)
                ? BlockSpawner.Instance.gridManager
                : FindObjectOfType<GridManager>();

            if (gm != null)
            {
                bool removed = gm.RemoveTopRowAndCollapse(true);

                // 최상단에 블록이 없었더라도 게임을 이어가게 할지 여부는 선택.
                // 일반적으로는 '성공 판정'으로 보고 게임오버 해제.
                if (removed)
                {
                    // 게임오버 해제 & 패널 닫기 & 스폰 재개
                    GameManager.Instance.isGameOver = false;
                    if (GameManager.Instance.gameOverPanel != null)
                        GameManager.Instance.gameOverPanel.SetActive(false);

                    if (BlockSpawner.Instance != null)
                        BlockSpawner.Instance.canSpawn = true;

                    if (SoundManager.Instance != null)
                        SoundManager.Instance.PlayButtonSound();
                }
            }
        }
        else
        {
            GameManager.Instance.ShowNotice();
        }
    }


    public void GenerateRewards()
    {
        ClearContent();

        // 1) 코인 보상
        int coinMin = Mathf.Min(coinRewardRange.x, coinRewardRange.y);
        int coinMax = Mathf.Max(coinRewardRange.x, coinRewardRange.y);
        int coinAmount = UnityEngine.Random.Range(coinMin, coinMax + 1); // int는 상한 제외라 +1

        if (coin != null && coinAmount > 0)
        {
            coin.AddCoins(coinAmount);
            AddRewardUI(coin.icon, coinAmount);
        }

        // 2) 아이템 보상 (각 아이템은 독립적으로 '줄 수도/안 줄 수도')
        foreach (var rule in itemRewards)
        {
            if (rule == null || rule.item == null) continue;

            // 드랍 판정
            if (UnityEngine.Random.value <= rule.dropChance)
            {
                int minC = Mathf.Min(rule.countRange.x, rule.countRange.y);
                int maxC = Mathf.Max(rule.countRange.x, rule.countRange.y);
                int count = UnityEngine.Random.Range(minC, maxC + 1);

                if (count > 0)
                {
                    rule.item.AddCount(count);
                    AddRewardUI(rule.item.icon, count);
                }
            }
        }
    }

    private void AddRewardUI(Sprite icon, int count)
    {
        if (rewardPrefab == null || content == null) return;
        var go = Instantiate(rewardPrefab, content);
        var ui = go.GetComponent<RewardEntryUI>();
        if (ui != null)
            ui.Set(icon, count);
    }

    private void ClearContent()
    {
        if (content == null) return;
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            Destroy(content.GetChild(i).gameObject);
        }
    }
}

[Serializable]
public class ItemRewardRule
{
    public Item item;

    [Range(0f, 1f)]
    public float dropChance = 0.5f;      // 드랍 확률 (0~1)

    public Vector2Int countRange = new Vector2Int(1, 5); // 지급 갯수 [min, max]
}
