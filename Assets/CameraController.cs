using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotationSpeed = 100f;        // 회전 각도 자체 (고정값)
    public float returnSpeed = 350f;           // 복귀 속도
    public float mouseThreshold = 160f;      // 픽셀 기준 거리

    private float screenCenterX;
    private bool isLeftLook = false;
    private bool isRightLook = false;

    private float leftY = -100f;     // 왼쪽 회전 각도
    private float rightY = 100f;     // 오른쪽 회전 각도
    private float frontY = 0f;      // 기본 각도
    public FlashController flashController;
    void Start()
    {
        screenCenterX = Screen.width / 2f;
        //flashController = Camera.main.GetComponent<FlashController>();
    }

    void Update()
    {

        float mouseX = Input.mousePosition.x;
        float delta = mouseX - screenCenterX;

        if (delta < -mouseThreshold)
        {
            isLeftLook = true;
            isRightLook = false;
        }
        else if (delta > mouseThreshold)
        {
            isRightLook = true;
            isLeftLook = false;
        }
        else
        {
            isLeftLook = false;
            isRightLook = false;
        }

        float targetY = frontY;

        if (isLeftLook)
            targetY = leftY;
        else if (isRightLook)
            targetY = rightY;

        // CameraController.cs 안
        if (flashController != null)
        {
            flashController.isSideView = (isLeftLook || isRightLook);
        }
        else if(flashController==null)
        {

        }
        else if (isLeftLook || isRightLook)
            flashController.isSideView = true;
        else
            flashController.isSideView = false;

        // 현재 y각 → 목표 y각도로 부드럽게 회전
        Vector3 angles = transform.eulerAngles;
        float newY = Mathf.LerpAngle(angles.y, targetY, Time.deltaTime * returnSpeed);
        transform.eulerAngles = new Vector3(angles.x, newY, angles.z);
    }
    public bool IsLookingLeft => isLeftLook;
    public bool IsLookingRight => isRightLook;
}
