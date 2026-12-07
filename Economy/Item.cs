using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Game/Item", order = 1)]
public class Item : ScriptableObject
{
    public enum ItemType
    {
        SingleBlockRemove,  // 블록 하나 삭제
        SameValueBlockRemove  // 동일한 값의 모든 블록 삭제
    }

    public ItemType itemType;
    public Sprite icon;
    [SerializeField] private int count;
    [SerializeField] private int price;


    // 아이템 사용
    public bool UseItem()
    {
        if (count > 0)
        {
            count--;
            return true;
        }
        return false;
    }

    // 아이템 갯수 반환
    public int GetCount()
    {
        return count;
    }

    // 아이템 갯수 추가
    public void AddCount(int amount)
    {
        count += amount;
    }

    public int GetPrice()
    {
        return price;
    }
}
