using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float rotationSpeed = 3f;
    public float returnSpeed = 2f;

    private bool isFreeY = false;
    private float targetY = 0f;

    void Update()
    {
        // 스페이스바로 Y축 고정 여부 토글
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isFreeY = !isFreeY;
        }

        if (isFreeY)
        {
            // 마우스 X축 이동 → Y축 회전
            float mouseX = Input.GetAxis("Mouse X");
            transform.Rotate(Vector3.up, mouseX * rotationSpeed, Space.World);
        }
        else
        {
            // Y축을 자연스럽게 0으로 회전 복귀
            Vector3 angles = transform.eulerAngles;
            float currentY = angles.y;

            float newY = Mathf.LerpAngle(currentY, targetY, Time.deltaTime * returnSpeed);
            transform.eulerAngles = new Vector3(angles.x, newY, angles.z);
        }
    }
}