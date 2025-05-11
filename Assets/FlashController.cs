using UnityEngine;

public class FlashController : MonoBehaviour
{
    public Light flashLight;
    public Transform flashTransform;
    public LayerMask aimLayerMask;

    public bool flashlightEnabled = false; // 외부에서 시야 조건이 true일 때만 true로 설정

    void Start()
    {
        flashLight.enabled = false;
    }

    void Update()
    {
        if (flashlightEnabled && Input.GetMouseButton(0))
        {
            flashLight.enabled = true;

            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 100f, aimLayerMask))
            {
                Vector3 dir = hit.point - flashTransform.position;
                flashTransform.rotation = Quaternion.LookRotation(dir);
            }
        }
        else
        {
            flashLight.enabled = false;
        }
    }
}
