using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HudManager : MonoBehaviour
{
    public static HudManager Instance;

    public bool uiActive;

    public Button settingBtn;
    public Button xBtn;
    public GameObject settingPanel;
    public GameObject gameExitPanel;

    public Toggle bgmMuteToggle;
    public Image bgmMuteImage;
    public Scrollbar bgmVolumeSlider;

    public Toggle sfxMuteToggle;
    public Image sfxMuteImage;
    public Scrollbar sfxVolumeSlider;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        settingBtn.onClick.AddListener(ActiveGameObject);
        xBtn.onClick.AddListener(DeactiveGameObject);

        bgmMuteToggle.onValueChanged.AddListener(BgmMuteClick);
        bgmVolumeSlider.onValueChanged.AddListener(BgmVolumeSliderChange);
        sfxMuteToggle.onValueChanged.AddListener(SfxMuteClick);
        sfxVolumeSlider.onValueChanged.AddListener(SfxVolumeSliderChange);
    }

    void Update()
    {
        // 다른 플랫폼과의 충돌을 피하기 위해
        if (Application.platform == RuntimePlatform.Android)
        {
            // 뒤로가기 버튼 (ESC 키)가 눌렸는지 확인
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                gameExitPanel.SetActive(true);
                uiActive = true;
            }
        }
    }

    private void OnApplicationQuit()
    {
        GameSaveManager.Instance.SaveGame();
    }

    public void YesBtnClick()
    {
        SoundManager.Instance.PlayButtonSound();
        Application.Quit();
    }

    public void NoBtnClick()
    {
        SoundManager.Instance.PlayButtonSound();

        gameExitPanel.SetActive(false);
        uiActive = false;
    }

    public void ActiveGameObject()
    {
        SoundManager.Instance.PlayButtonSound();

        uiActive = true;
        settingPanel.SetActive(true);
    }

    public void DeactiveGameObject()
    {
        SoundManager.Instance.PlayButtonSound();

        uiActive = false;
        settingPanel.SetActive(false);
    }

    void BgmMuteClick(bool isOn)
    {
        SoundManager.Instance.PlayButtonSound();

        if (isOn)
        {
            bgmMuteImage.enabled = false;
            SoundManager.Instance.bgmSource.mute = false;
        }
        else
        {
            bgmMuteImage.enabled = true;
            SoundManager.Instance.bgmSource.mute = true;
        }
    }

    void BgmVolumeSliderChange(float value)
    {
        SoundManager.Instance.bgmSource.volume = value;
    }

    void SfxMuteClick(bool isOn)
    {
        SoundManager.Instance.PlayButtonSound();

        if (isOn)
        {
            sfxMuteImage.enabled = false;
            SoundManager.Instance.sfxSource.mute = false;
        }
        else
        {
            sfxMuteImage.enabled = true;
            SoundManager.Instance.sfxSource.mute = true;
        }
    }

    void SfxVolumeSliderChange(float value)
    {
        SoundManager.Instance.sfxSource.volume = value;
    }
}
