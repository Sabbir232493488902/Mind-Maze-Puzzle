using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Start screen, in-game HUD, win screen and fail screen.
public class GameUI : MonoBehaviour
{
    public static GameUI Instance { get; private set; }

    // Survives level restarts, so the start screen only shows once.
    private static bool hasStarted;

    [Header("Panels")]
    public GameObject startPanel;
    public GameObject hudPanel;
    public GameObject winPanel;
    public GameObject losePanel;

    [Header("Buttons")]
    public Button playButton;
    public Button playAgainButton;
    public Button menuButton;

    [Header("Texts")]
    public TMP_Text winStatsText;
    public TMP_Text loseText;

    [Header("References")]
    public CameraFollow cameraFollow;
    public LevelTimer levelTimer;

    public float restartDelay = 1.2f;

    private bool finished;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        hasStarted = false;
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (playButton != null) playButton.onClick.AddListener(StartGame);
        if (playAgainButton != null) playAgainButton.onClick.AddListener(PlayAgain);
        if (menuButton != null) menuButton.onClick.AddListener(BackToMenu);

        winPanel.SetActive(false);
        losePanel.SetActive(false);

        if (hasStarted)
        {
            BeginPlay(true);
        }
        else
        {
            startPanel.SetActive(true);
            hudPanel.SetActive(false);
            Time.timeScale = 0f;
        }
    }

    void Update()
    {
        if (startPanel.activeSelf &&
            (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)))
            StartGame();
    }

    public void StartGame()
    {
        hasStarted = true;
        BeginPlay(false);
    }

    void BeginPlay(bool instant)
    {
        startPanel.SetActive(false);
        hudPanel.SetActive(true);
        Time.timeScale = 1f;

        if (cameraFollow != null)
            cameraFollow.BeginFollow(instant);
    }

    public void ShowWin()
    {
        if (finished) return;
        finished = true;
        Time.timeScale = 0f;

        hudPanel.SetActive(false);
        winPanel.SetActive(true);

        if (winStatsText != null)
        {
            int collected = PointManager.Instance != null ? PointManager.Instance.Points : 0;
            int total = PointManager.Instance != null ? PointManager.Instance.TotalCrystals : 0;
            float timeLeft = levelTimer != null ? levelTimer.TimeRemaining : 0f;
            winStatsText.text = "Crystals: " + collected + "/" + total + "\nTime Left: " + Mathf.CeilToInt(timeLeft) + "s";
        }
    }

    public void ShowLose(string reason)
    {
        if (finished) return;
        finished = true;
        Time.timeScale = 0f;

        if (loseText != null)
            loseText.text = reason;
        losePanel.SetActive(true);
        StartCoroutine(RestartAfterDelay());
    }

    // Called by traps and the timer. Falls back to a plain restart if there is no UI.
    public static void Fail(string reason)
    {
        if (Instance != null)
            Instance.ShowLose(reason);
        else
            ReloadLevel();
    }

    IEnumerator RestartAfterDelay()
    {
        yield return new WaitForSecondsRealtime(restartDelay);
        ReloadLevel();
    }

    void PlayAgain()
    {
        ReloadLevel();
    }

    void BackToMenu()
    {
        hasStarted = false;
        ReloadLevel();
    }

    static void ReloadLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
