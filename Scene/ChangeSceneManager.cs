using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ChangeSceneManager : MonoBehaviour
{
    public static ChangeSceneManager Instance;

    private bool isLoading = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // 씬 로드 완료시 콜백 등록
            SceneManager.sceneLoaded += OnSceneLoade;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        // 콜백 해제(메모리릭 방지)
        SceneManager.sceneLoaded -= OnSceneLoade;
    }

    private void OnSceneLoade(Scene scene, LoadSceneMode mode)
    {
        isLoading = false;

        if (scene.name == "InGame")
        {
            StartCoroutine(LoadAfterUIReady());
        }
    }

    private IEnumerator LoadAfterUIReady()
    {
        // BlockSpawner, GridManager, gridPanel 준비될 때까지 대기
        while (BlockSpawner.Instance == null ||
               BlockSpawner.Instance.gridManager == null ||
               BlockSpawner.Instance.gridPanel == null)
        {
            yield return null;
        }

        // 레이아웃 계산(한 프레임) + gridPanel 사이즈 유효해질 때까지 대기
        yield return new WaitForEndOfFrame();
        var panel = BlockSpawner.Instance.gridPanel;
        while (panel.rect.width <= 0f || panel.rect.height <= 0f)
            yield return null;

        GameSaveManager.Instance.LoadGameState();
    }

    public void GameLoad()
    {
        if (isLoading) return;
        isLoading = true;

        // 1. 씬 전환 시 사용되는 임시 데이터가 있는지 확인
        if (GameSaveManager.Instance.blocksDataTemp != null && GameSaveManager.Instance.blocksDataTemp.Count > 0)
        {
            SceneManager.LoadScene("InGame");
        }
        // 2. 임시 데이터가 없다면, 영구 저장된 데이터가 있는지 확인
        else if (GameSaveManager.Instance.HasSavedGame())
        {
            // 영구 데이터를 불러와서 임시 데이터에 옮겨 놓습니다.
            GameSaveManager.Instance.LoadGame();
            SceneManager.LoadScene("InGame");
        }
        else
        {
            // 임시 데이터와 영구 데이터 모두 없으면 새 게임 시작
            if (CurrencyManager.Instance.UseTicket())
            {
                if (CurrencyManager.Instance.main != null)
                {
                    CurrencyManager.Instance.main.UpdateTicketUI();
                    CurrencyManager.Instance.main.SetGameStartButtonInteractable(false);
                }
                // 새 게임 시작 시 임시 데이터가 남아있지 않도록 초기화
                GameSaveManager.Instance.ClearTempData();
                SceneManager.LoadScene("InGame");
            }
            else
            {
                isLoading = false;

                MainUIManager main;

                var obj = GameObject.Find("MainUIManager");
                if (obj != null)
                {
                    main = obj.GetComponent<MainUIManager>();
                    main.ShowNotice();
                }
            }
        }

        SoundManager.Instance.bgmSource.clip = SoundManager.Instance.gameBGM;
        SoundManager.Instance.PlayBGMSound();
    }

    public void MainLoad()
    {
        if (isLoading) return;
        isLoading = true;

        // InGame 씬에서 Main 씬으로 돌아갈 때, 현재 게임 상태를 임시 저장합니다.
        if (GameManager.Instance != null && !GameManager.Instance.isGameOver)
        {
            GameSaveManager.Instance.SaveGameState();
        }
        else
        {
            // 게임오버 상태라면 임시 데이터를 초기화합니다.
            GameSaveManager.Instance.ClearTempData();
        }

        Debug.Log("[ChangeSceneManager] Main 씬 로드 시도");
        SceneManager.LoadScene("Main");
        SoundManager.Instance.bgmSource.clip = SoundManager.Instance.mainBGM;
        SoundManager.Instance.PlayBGMSound();
    }

    public void RestartInGameFresh()
    {
        if (isLoading) return;
        isLoading = true;

        // 혹시 모를 BGM 정리(선택)
        SoundManager.Instance.bgmSource.clip = SoundManager.Instance.gameBGM;
        SoundManager.Instance.PlayBGMSound();

        // InGame 씬 재로딩
        SceneManager.LoadScene("InGame");
    }
}
