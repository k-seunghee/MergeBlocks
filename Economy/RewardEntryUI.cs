using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RewardEntryUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI countText;

    public void Set(Sprite icon, int count)
    {
        if (iconImage) iconImage.sprite = icon;
        if (countText) countText.text = $"x{count}";
    }
}
