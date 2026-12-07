using UnityEngine;

[CreateAssetMenu(fileName = "New Coin", menuName = "Game/Coin", order = 1)]
public class Coin : ScriptableObject
{
    public int coins;
    public Sprite icon;

    // 코인 사용
    public bool UseCoins(int amount)
    {
        if (coins < amount) return false;

        coins -= amount;
        return true;
    }

    // 코인 추가
    public void AddCoins(int amount)
    {
        coins += amount;
    }

    // 코인 개수 반환
    public int GetCoins()
    {
        return coins;
    }
}
