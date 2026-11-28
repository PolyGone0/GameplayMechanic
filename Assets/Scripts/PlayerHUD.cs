using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform fillBar;
    [SerializeField] private Image PowerIcon;
    [SerializeField] private Sprite SummonIcon;
    [SerializeField] private Sprite CastIcon;

    [Header("Settings")]
    [SerializeField] private float chargeDuration = 10f;
    [SerializeField] private float maxBarWidth = 100f;

    [Header("Extras")]
    [SerializeField] private Attack attackScript;

    private float currentCharge = 0f;
    private bool isCharging = true;

    void Start()
    {
        if (fillBar != null)
        {
            fillBar.sizeDelta = new Vector2(currentCharge, maxBarWidth);
        }
    }

    void Update()
    {
        WhileCasting();

        if (isCharging)
        {
            ChargeOverTime();
        }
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
}
