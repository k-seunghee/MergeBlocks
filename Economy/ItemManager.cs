using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ItemManager : MonoBehaviour
{
    public static ItemManager Instance;

    // 각 아이템 타입별로 하나씩만 존재
    public Item singleBlockRemoveItem;
    public Item sameValueBlockRemoveItem;

    public TextMeshProUGUI singleBlockRemoveText;
    public TextMeshProUGUI sameValueBlockRemoveText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateItemUI();
    }

    // 아이템 UI 업데이트
    public void UpdateItemUI()
    {
        if (singleBlockRemoveText != null)
            singleBlockRemoveText.text = singleBlockRemoveItem.GetCount().ToString();

        if (sameValueBlockRemoveText != null)
            sameValueBlockRemoveText.text = sameValueBlockRemoveItem.GetCount().ToString();
    }

    // SingleBlockRemove 아이템 개수 반환
    public int GetSingleBlockRemoveCount()
    {
        return singleBlockRemoveItem.GetCount();
    }

    // SameValueBlockRemove 아이템 개수 반환
    public int GetSameValueBlockRemoveCount()
    {
        return sameValueBlockRemoveItem.GetCount();
    }

    // 아이템 사용 (일반화된 방법)
    public bool UseItem(Item.ItemType itemType)
    {
        bool result = false;
        if (itemType == Item.ItemType.SingleBlockRemove)
        {
            result = singleBlockRemoveItem.UseItem();
        }
        else if (itemType == Item.ItemType.SameValueBlockRemove)
        {
            result = sameValueBlockRemoveItem.UseItem();
        }

        if (result)
            UpdateItemUI();

        return result;
    }
}
