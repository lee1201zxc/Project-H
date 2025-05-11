using UnityEngine;
using UnityEngine.UI;
public class FlashController : MonoBehaviour
{
    public Light flashLight;
    public Transform flashTransform;
    public LayerMask aimLayerMask;

    public bool isSideView = false;  // 왼쪽/오른쪽 시야일 때 true로 외부에서 설정
    public bool isClicking = false;  // 마우스 클릭 중인지 추적

    public Image flashOverlay;
    private float flashDuration = 0.2f;  // 번쩍이는 지속 시간 (초)
    private float flashTimer = 0f;       // 현재 번쩍임 시간
    public int flashagain = 0;
    void Start()
    {
        flashLight.enabled = false;
        if (flashOverlay != null)
            flashOverlay.color = new Color(1f, 1f, 1f, 0f); // 시작은 투명
    }

    void Update()
    {
        // 마우스 클릭 여부 갱신
        isClicking = Input.GetMouseButton(0);

        // 조건: 시야가 왼쪽 or 오른쪽 + 클릭 중일 때만 라이트 켜기
        if (isSideView && isClicking)
        {
            flashLight.enabled = true;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, aimLayerMask))
            {
                Vector3 direction = hit.point - flashTransform.position;
                flashTransform.rotation = Quaternion.LookRotation(direction);
            }
            if(Input.GetMouseButtonDown(1)&&flashagain==0)
            {
                flashagain = 1;
                TriggerFlashOverlay();
            }
        }
        else
        {
            flashLight.enabled = false;
        }
        UpdateFlashOverlay();
    }
    void TriggerFlashOverlay()
    {
        flashTimer = flashDuration;

        if (flashOverlay != null)
        {
            flashOverlay.color = new Color(1f, 1f, 1f, 1f); // 완전히 하얗게
        }
    }
    void UpdateFlashOverlay()
    {
        if (flashOverlay == null || flashTimer <= 0f)
        {
            flashagain = 0;
            return;
        }

        flashTimer -= Time.deltaTime;

        float alpha = Mathf.Lerp(0f, 1f, flashTimer / flashDuration); // 점점 투명해짐
        flashOverlay.color = new Color(1f, 1f, 1f, alpha);
       
    }
    public bool IsBlasting()
    {
        return flashTimer > 0f;
    }

}
