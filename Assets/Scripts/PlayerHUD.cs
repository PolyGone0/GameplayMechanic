using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform fillBar;
    [SerializeField] private Image PowerIcon;
    [SerializeField] private Sprite SummonIcon;
    [SerializeField] private Sprite CastIcon;
    [SerializeField] private GameObject StartUI;
    [SerializeField] private GameObject EndUI;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private TextMeshProUGUI endGameTimer;

    [Header("Settings")]
    [SerializeField] private float chargeDuration = 1f;
    [SerializeField] private float maxBarWidth = 100f;

    [Header("Extras")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Attack attackScript;

    private float currentCharge;
    private bool isCharging = true;
    private float elapsedTime = 0f;
    private bool timerIsRunning = false;

    void Start()
    {
        currentCharge = 1f;
        playerInput.SwitchCurrentActionMap("UI");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (fillBar != null)
        {
            fillBar.sizeDelta = new Vector2(currentCharge, maxBarWidth);
        }
    }

    void Update()
    {
        WhileCasting();

        if (timerIsRunning)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerDisplay(elapsedTime);
        }

        if (isCharging)
        {
            ChargeOverTime();
        }
    }

    public void startGame()
    {
        playerInput.SwitchCurrentActionMap("Player");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        StartUI.SetActive(false);
        timerIsRunning = true;
        timerText.gameObject.SetActive(true);
    }

    public void endGame()
    {
        playerInput.SwitchCurrentActionMap("UI");
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        timerIsRunning = false;
        timerText.gameObject.SetActive(false);
        endGameTimer.text = timerText.text;
        EndUI.gameObject.SetActive(true);
    }

    private void UpdateTimerDisplay(float timeToDisplay)
    {
        float seconds = Mathf.FloorToInt(timeToDisplay % 60);
        float minutes = Mathf.FloorToInt(timeToDisplay / 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    private void ChargeOverTime()
    {
        currentCharge += Time.deltaTime / chargeDuration;

        currentCharge = Mathf.Clamp01(currentCharge);

        fillBar.sizeDelta = new Vector2(currentCharge * maxBarWidth, maxBarWidth);

        if (currentCharge >= 1f)
        {
            isCharging = false;
            OnChargeComplete();
        }
    }

    private void OnChargeComplete()
    {
        Debug.Log("The bar is fully charged!");
        attackScript.canSpecial = true;
    }
    public void ResetAndRecharge()
    {
        currentCharge = 0f;
        fillBar.sizeDelta = new Vector2(0f, maxBarWidth);
        isCharging = true;
    }

    private void WhileCasting()
    {
        if (attackScript.isCasting)
            PowerIcon.sprite = CastIcon;
        else
            PowerIcon.sprite = SummonIcon;
    }
    public void restart()
    {
        SceneManager.LoadScene("SampleScene");
    }

    public void exit()
    {
        Application.Quit();
    }

}
