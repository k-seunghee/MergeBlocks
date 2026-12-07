using System;
using UnityEngine;

public class CurrencyManager : MonoBehaviour 
{ 
    public static CurrencyManager Instance; 
    public MainUIManager main; 

    public int maxTicket = 30;
    public int ticketRechargeSeconds = 60; // 1분

    public Coin coin; // ScriptableObject로 만든 Coin
    public Coin dia; // ScriptableObject로 만든 Dia
    public int tickets { get; private set; } 
    
    private DateTime lastTicketTimestamp; 

    const string Ticket_KEY = "Tickets"; 
    const string TICKET_TIMESTAMP_KEY = "LastTicketTimestamp"; 

    private void Awake() 
    { 
        if (Instance == null) 
        { 
            Instance = this; 
            DontDestroyOnLoad(gameObject); 
            Load(); 
        } 
        else 
        { 
            Destroy(gameObject); 
        } 
    } 
    
    private void Start() 
    {
        UpdateTicketByTime(); 
        var obj = GameObject.Find("MainUIManager"); 
        if (obj != null) 
            main = obj.GetComponent<MainUIManager>(); 
        main?.UpdateTicketTimer(SecondsToNextTicket(), tickets >= maxTicket); 
    }
    
    private float ticketCheckTimer = 0f; 
    private const float ticketCheckInterval = 1f; 
    
    void Update() 
    { 
        if (tickets < maxTicket) 
        { 
            ticketCheckTimer += Time.deltaTime; 
            if (ticketCheckTimer >= ticketCheckInterval) 
            { 
                ticketCheckTimer = 0f; 
                UpdateTicketByTime(); 
                main?.UpdateTicketTimer(SecondsToNextTicket(), tickets >= maxTicket); 
            } 
        } 
        else 
            main?.UpdateTicketTimer(0, true); 
    } 
    
    // 저장/불러오기
    public void Load() 
    {
        //tickets = PlayerPrefs.GetInt(Ticket_KEY, maxTicket); 
        //string timeStr = PlayerPrefs.GetString(TICKET_TIMESTAMP_KEY, ""); 
        //if (string.IsNullOrEmpty(timeStr)) 
        //    lastTicketTimestamp = DateTime.UtcNow; 
        //else 
        //    lastTicketTimestamp = DateTime.Parse(timeStr, null, System.Globalization.DateTimeStyles.RoundtripKind); 
        tickets = SecurePrefs.GetInt(Ticket_KEY, maxTicket);
        string timeStr = SecurePrefs.GetString(TICKET_TIMESTAMP_KEY, "");
        if (string.IsNullOrEmpty(timeStr))
            lastTicketTimestamp = DateTime.UtcNow;
        else
            lastTicketTimestamp = DateTime.Parse(timeStr, null, System.Globalization.DateTimeStyles.RoundtripKind);
    } 
    
    public void Save() 
    {
        //PlayerPrefs.SetInt(Ticket_KEY, tickets); 
        //PlayerPrefs.SetString(TICKET_TIMESTAMP_KEY, lastTicketTimestamp.ToString("o")); 
        //PlayerPrefs.Save(); 
        SecurePrefs.SetInt(Ticket_KEY, tickets);
        SecurePrefs.SetString(TICKET_TIMESTAMP_KEY, lastTicketTimestamp.ToString("o"));
    } 
    
    // 코인 사용/획득
    public bool UseCoins(int amount) 
    { 
        if (coin.GetCoins() < amount) return false;
        coin.UseCoins(amount); 
        if (main != null) main.UpdateCoinUI(); 
        return true; 
    } 
    
    public void AddCoins(int amount) 
    { 
        coin.AddCoins(amount); 
        if (main != null) main.UpdateCoinUI(); 
    } 
    
    //----------------------------------------------------------------------------- 
    
    // 다이아 사용/획득
    public bool UseDia(int amount) 
    { 
        if (dia.GetCoins() < amount) return false; 
        dia.UseCoins(amount); 
        if (main != null) main.UpdateDiaUI(); 
        return true; 
    } 
    
    public void AddDias(int amount) 
    { 
        dia.AddCoins(amount); 
        if (main != null) main.UpdateDiaUI(); 
    } 
    
    //----------------------------------------------------------------------------- 

    // 티켓 사용
    public bool UseTicket(int amount = 1) 
    { 
        if (tickets < amount) return false; 
        tickets -= amount; 
        if (tickets < maxTicket && tickets + amount == maxTicket) 
        { 
            lastTicketTimestamp = DateTime.UtcNow; 
        } 
        Save(); 
        if (main != null) 
        { 
            main.UpdateTicketUI(); 
            main.UpdateTicketTimer(SecondsToNextTicket(), tickets >= maxTicket); 
        } 
        return true; 
    } 
    
    public void AddTicket(int amount = 1) 
    { 
        UpdateTicketByTime(); 
        tickets = Mathf.Min(maxTicket, tickets + amount); 
        Save(); 
        if (main != null) 
        { 
            main.UpdateTicketUI(); 
            main.UpdateTicketTimer(SecondsToNextTicket(), tickets >= maxTicket); 
        } 
    } 
    
    // 티켓 자동 충전
    public void UpdateTicketByTime() 
    { 
        if (tickets >= maxTicket) 
        { 
            lastTicketTimestamp = DateTime.UtcNow; 
            if (main != null) 
            { 
                main.UpdateTicketUI(); 
                main.UpdateTicketTimer(0, true); 
            } 
            return; 
        } 
        DateTime now = DateTime.UtcNow; 
        TimeSpan elapsed = now - lastTicketTimestamp;
        int rechargeCount = (int)(elapsed.TotalSeconds / ticketRechargeSeconds); 
        if (rechargeCount > 0) 
        { 
            int newTicket = Mathf.Min(maxTicket, tickets + rechargeCount); 
            double remainder = elapsed.TotalSeconds - (rechargeCount * ticketRechargeSeconds); 

            tickets = newTicket; 

            if (tickets == maxTicket) 
                lastTicketTimestamp = now; 
            else 
                lastTicketTimestamp = now.AddSeconds(-remainder); 
            
            Save(); 
            if (main != null) 
            { 
                main.UpdateTicketUI(); main.UpdateTicketTimer(SecondsToNextTicket(), tickets >= maxTicket); 
            } 
        } 
    } 
    
    public int SecondsToNextTicket() 
    { 
        if (tickets >= maxTicket) return 0; 
        TimeSpan elapsed = DateTime.UtcNow - lastTicketTimestamp; 
        int left = ticketRechargeSeconds - (int)elapsed.TotalSeconds % ticketRechargeSeconds; 
        return Mathf.Max(0, left); 
    } 
}