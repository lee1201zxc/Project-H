using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotationSpeed = 100f;        // 회전 각도 자체 (고정값)
    public float returnSpeed = 350f;           // 복귀 속도
    public float mouseThreshold = 130f;      // 픽셀 기준 거리

    private float screenCenterX;
    private bool isLeftLook = false;
    private bool isRightLook = false;

    private float leftY = -85f;     // 왼쪽 회전 각도
    private float rightY = 85f;     // 오른쪽 회전 각도
    private float frontY = 0f;      // 기본 각도

    void Start()
    {
        screenCenterX = Screen.width / 2f;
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

        // 현재 y각 → 목표 y각도로 부드럽게 회전
        Vector3 angles = transform.eulerAngles;
        float newY = Mathf.LerpAngle(angles.y, targetY, Time.deltaTime * returnSpeed);
        transform.eulerAngles = new Vector3(angles.x, newY, angles.z);
    }
}

//using UnityEngine;

//public class CameraController : MonoBehaviour
//{
//    public float rotationSpeed = 3f;
//    public float returnSpeed = 2f;

//    private bool isFreeY = false;
//    private float targetY = 0f;

//    void Update()
//    {
//        // 스페이스바로 Y축 고정 여부 토글
//        if (Input.GetMouseButtonDown(1))
//        {
//            isFreeY = !isFreeY;
//        }

//        if (isFreeY)
//        {
//            // 마우스 X축 이동 → Y축 회전
//            float mouseX = Input.GetAxis("Mouse X");
//            transform.Rotate(Vector3.up, mouseX * rotationSpeed, Space.World);
//        }
//        else
//        {
//            // Y축을 자연스럽게 0으로 회전 복귀
//            Vector3 angles = transform.eulerAngles;
//            float currentY = angles.y;

//            float newY = Mathf.LerpAngle(currentY, targetY, Time.deltaTime * returnSpeed);
//            transform.eulerAngles = new Vector3(angles.x, newY, angles.z);
//        }
//    }
//}