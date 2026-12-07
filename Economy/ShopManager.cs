using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public Transform content;
    public GameObject itemPrefab;
    public List<Item> items;

    public GameObject buyPanel;
    public Image itemIcon;
    public GameObject noticePanel;

    public Item buyItem;

    private void Start()
    {
        for (int i = 0; i < items.Count; i++)
        {
            GameObject item = Instantiate(itemPrefab, content);

            Item currentItem = items[i];

            TextMeshProUGUI itemName = item.transform.Find("Name").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI itemPrice = item.transform.Find("Price").GetComponent<TextMeshProUGUI>();
            Image itemIcon = item.transform.Find("Icon").GetComponent<Image>();
            Button purchaseButton = item.GetComponent<Button>();

            // 아이템의 이름, 가격, 아이콘 설정
            itemName.text = currentItem.name;
            itemPrice.text = currentItem.GetPrice().ToString();
            itemIcon.sprite = currentItem.icon;

            // 구매 버튼 클릭 시 아이템 구매 처리
            purchaseButton.onClick.AddListener(() => OnItemClick(currentItem));
        }
    }

    private void OnItemClick(Item item)
    {
        SoundManager.Instance.PlayButtonSound();
        
        buyItem = item;
        itemIcon.sprite = buyItem.icon;
        buyPanel.SetActive(true);
    }

    // 아이템 구매
    public void PurchaseItem()
    {
        SoundManager.Instance.PlayButtonSound();
        
        buyPanel.SetActive(false);

        if (CurrencyManager.Instance.coin.GetCoins() >= buyItem.GetPrice())
        {
            // 코인 차감
            CurrencyManager.Instance.UseCoins(buyItem.GetPrice());

            // 아이템 개수 증가
            buyItem.AddCount(1);
        }
        else
        {
            StartCoroutine(DeactivePanel(noticePanel));
        }
    }

    public void NoPurchaseItem()
    {
        SoundManager.Instance.PlayButtonSound();
        
        buyPanel.SetActive(false);
    }

    IEnumerator DeactivePanel(GameObject panel)
    {
        SoundManager.Instance.PlayGameSound(SoundManager.Instance.error);
        
        panel.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        panel.SetActive(false);
    }
}
