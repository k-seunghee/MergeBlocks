using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Block : MonoBehaviour
{
    public int value = 2;
    public Button button;
    public TextMeshProUGUI text;
    public Image image;

    void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();
        if (button == null)
            button = GetComponent<Button>();

        UpdateText();
        UpdateColor(value);

        // 버튼 클릭 시 동작 연결
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            if (GameManager.Instance.singleBlockRemoveMode)
            {
                BlockSpawner.Instance.RemoveSingleBlock(this);
            }
            if (GameManager.Instance.sameValueBlockRemoveMode)
            {
                BlockSpawner.Instance.RemoveSameValueBlocks(this);
            }
        }); ;
    }

    public void SetValue(int newValue)
    {
        value = newValue;
        UpdateText();
        UpdateColor(newValue);
    }

    private void UpdateText()
    {
        if (text != null)
            text.text = value.ToString();
    }

    private void UpdateColor(int newValue)
    {
        if (image == null) return;
        switch (newValue / 2)
        {
            case 1: 
                image.color = new Color32(255, 100, 0, 255);
                text.color = Color.black; 
                return;
            case 2: 
                image.color = new Color32(0, 200, 150, 255); 
                text.color = Color.black; 
                return;
            case 4: 
                image.color = new Color32(180, 0, 255, 255);
                text.color = Color.black; 
                return;
            case 8: 
                image.color = new Color32(100, 255, 50, 255);
                text.color = Color.black; 
                return;
            case 16: 
                image.color = new Color32(50, 0, 200, 255);
                text.color = Color.white;
                return;
            case 32: 
                image.color = new Color32(255, 180, 60, 255);
                text.color = Color.black;
                return;
            case 64: 
                image.color = new Color32(30, 100, 255, 255);
                text.color = Color.black;
                return;
            case 128: 
                image.color = new Color32(200, 50, 100, 255);
                text.color = Color.black;
                return;
            case 256: 
                image.color = new Color32(120, 220, 40, 255);
                text.color = Color.black;
                return;
            case 512: 
                image.color = new Color32(90, 40, 200, 255);
                text.color = Color.black;
                return;
            case 1024: 
                image.color = new Color32(250, 60, 180, 255); 
                text.color = Color.black; 
                return;
            default: 
                image.color = Color.white; return;
        }
    }
}