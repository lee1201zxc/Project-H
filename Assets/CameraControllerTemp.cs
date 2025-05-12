using UnityEngine;

public class CameraControllerTemp : MonoBehaviour
{
    public float returnSpeed = 5f;

    private float leftY = -100f;
    private float rightY = 100f;
    private float frontY = 0f;
    private float backY = 180f;

    private float targetY = 0f;

    private bool isLeftLook = false;
    private bool isRightLook = false;

    public FlashController flashController;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            targetY = leftY;
            isLeftLook = true;
            isRightLook = false;
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            targetY = rightY;
            isRightLook = true;
            isLeftLook = false;
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            targetY = frontY;
            isLeftLook = false;
            isRightLook = false;
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            targetY = backY;
            isLeftLook = false;
            isRightLook = false;
        }

        // 부드럽게 회전
        Vector3 angles = transform.eulerAngles;
        float newY = Mathf.LerpAngle(angles.y, targetY, Time.deltaTime * returnSpeed);
        transform.eulerAngles = new Vector3(angles.x, newY, angles.z);

        // 플래시 컨트롤러에 현재 시야 정보 전달
        if (flashController != null)
        {
            flashController.isSideView = (isLeftLook || isRightLook);
        }
    }

    public bool IsLookingLeft => isLeftLook;
    public bool IsLookingRight => isRightLook;
}
