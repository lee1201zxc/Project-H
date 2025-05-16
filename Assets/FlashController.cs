using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FlashController : MonoBehaviour
{
    public Light flashLight;
    public Transform flashTransform;
    public LayerMask aimLayerMask;

    public bool isSideView = false;
    public bool isClicking = false;

    public Image flashOverlay;
    public TextMeshProUGUI batteryText; // 배터리 UI 표시용

    private float flashDuration = 0.2f;
    private float flashTimer = 0f;
    private float clickHoldTimer = 0f;

    public int flashagain = 0;

    [Header("배터리 설정")]
    public float battery = 100.0f;
    public float batteryDrainRightClick = 2.0f;
    public float batteryDrainLeftAmount = 0.1f;
    public float batteryDrainInterval = 0.25f;

    void Start()
    {
        flashLight.enabled = false;
        battery = 100.0f;

        if (flashOverlay != null)
            flashOverlay.color = new Color(1f, 1f, 1f, 0f);
    }

    void Update()
    {
        // Ctrl 키 누르고 있는지 확인
        isClicking = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

        // 0 이하일 땐 모두 차단
        if (battery <= 0f)
        {
            flashLight.enabled = false;
            UpdateFlashOverlay();
            UpdateBatteryText(); // UI는 계속 갱신
            return;
        }

        // ▶ Shift 키 눌렀을 때 즉시 소모
        if (isClicking && (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift)) && isSideView && flashagain == 0)
        {
            if (battery >= batteryDrainRightClick)
            {
                battery -= batteryDrainRightClick;
                flashagain = 1;
                TriggerFlashOverlay();
            }
        }

        // ▶ Ctrl 키 유지 시 0.25초마다 소모
        if (isSideView && isClicking)
        {
            if (battery >= batteryDrainLeftAmount)
            {
                flashLight.enabled = true;

                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100f, aimLayerMask))
                {
                    Vector3 direction = hit.point - flashTransform.position;
                    flashTransform.rotation = Quaternion.LookRotation(direction);
                }

                clickHoldTimer += Time.deltaTime;
                if (clickHoldTimer >= batteryDrainInterval)
                {
                    if (battery >= batteryDrainLeftAmount)
                    {
                        battery -= batteryDrainLeftAmount;
                        clickHoldTimer = 0f;
                    }
                    else
                    {
                        flashLight.enabled = false;
                        return;
                    }
                }
            }
        }
        else
        {
            flashLight.enabled = false;
            clickHoldTimer = 0f;
        }

        UpdateFlashOverlay();
        UpdateBatteryText(); // 항상 UI 갱신
    }


    void TriggerFlashOverlay()
    {
        flashTimer = flashDuration;
        if (flashOverlay != null)
            flashOverlay.color = new Color(1f, 1f, 1f, 1f);
    }

    void UpdateFlashOverlay()
    {
        if (flashOverlay == null || flashTimer <= 0f)
        {
            flashagain = 0;
            return;
        }

        flashTimer -= Time.deltaTime;
        float alpha = Mathf.Lerp(0f, 1f, flashTimer / flashDuration);
        flashOverlay.color = new Color(1f, 1f, 1f, alpha);
    }

    void UpdateBatteryText()
    {
        if (batteryText != null)
        {
            int displayValue = Mathf.CeilToInt(battery); // 소수점 버림
            batteryText.text = $"{displayValue}%";
        }
    }

    public bool IsBlasting()
    {
        return flashTimer > 0f;
    }
}
