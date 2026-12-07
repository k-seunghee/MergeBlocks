using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MainUIManager : MonoBehaviour
{
    public TextMeshProUGUI currentTicket;
    public TextMeshProUGUI currentCoin;
    public TextMeshProUGUI currentDia;

    public TextMeshProUGUI ticketTimerText;

    public Button shopBtn;
    public GameObject shopPanel;
    public Button closeBtn;

    public Button gameStartBtn;
    public GameObject noTicketPanel;

    private void Start()
    {
        CurrencyManager.Instance.main = this;
        UpdateCoinUI();
        UpdateTicketUI();
        UpdateDiaUI();

        shopBtn.onClick.AddListener(ActiveGameObject);
        closeBtn.onClick.AddListener(DeactiveGameObject);

        // 리스너 중복 방지
        gameStartBtn.onClick.RemoveAllListeners();
        gameStartBtn.onClick.AddListener(OnGameStartClicked);
        SetGameStartButtonInteractable(true);

        if (CurrencyManager.Instance != null)
        {
            int left = CurrencyManager.Instance.SecondsToNextTicket();
            bool full = CurrencyManager.Instance.tickets >= CurrencyManager.Instance.maxTicket;
            UpdateTicketTimer(left, full);
        }
    }

    // 실제로 ChangeSceneManager를 호출하는 안전한 래퍼
    private void OnGameStartClicked()
    {
        SoundManager.Instance.PlayButtonSound();
        ChangeSceneManager.Instance.GameLoad();
    }

    public void UpdateCoinUI()
    {
        currentCoin.text = CurrencyManager.Instance.coin.GetCoins().ToString();
    }

    public void UpdateTicketUI()
    {
        var cm = CurrencyManager.Instance;
        currentTicket.text = $"{cm.tickets}/{cm.maxTicket}";

        SetGameStartButtonInteractable(CurrencyManager.Instance.tickets > 0);

        int left = CurrencyManager.Instance.SecondsToNextTicket();
        bool full = CurrencyManager.Instance.tickets >= CurrencyManager.Instance.maxTicket;
        UpdateTicketTimer(left, full);
    }

    public void UpdateDiaUI()
    {
        currentDia.text = CurrencyManager.Instance.dia.GetCoins().ToString();
    }

    public void SetGameStartButtonInteractable(bool interactable)
    {
        if (gameStartBtn != null)
            gameStartBtn.interactable = interactable;
    }

    public void ActiveGameObject()
    {
        SoundManager.Instance.PlayButtonSound();
        shopPanel.SetActive(true);
    }

    public void DeactiveGameObject()
    {
        SoundManager.Instance.PlayButtonSound();
        shopPanel.SetActive(false);
    }

    public void UpdateTicketTimer(int secondsLeft, bool full)
    {
        if (ticketTimerText == null) return;

        if (full)
        {
            ticketTimerText.text = "FULL";
        }
        else
        {
            int m = secondsLeft / 60;
            int s = secondsLeft % 60;
            ticketTimerText.text = $"{m:00}:{s:00}";
        }
    }

    public void ShowNotice()
    {
        StartCoroutine(NoticePanel());
    }

    IEnumerator NoticePanel()
    {
        SoundManager.Instance.PlayGameSound(SoundManager.Instance.error);

        noTicketPanel.SetActive(true);
        yield return new WaitForSeconds(0.5f);
        noTicketPanel.SetActive(false);
    }
}
