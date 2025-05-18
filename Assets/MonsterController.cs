using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class MonsterController : MonoBehaviour
{
    public float teleportInterval = 2f; // 이동 간격
    public float respawnMinTime = 3f;
    public float respawnMaxTime = 6f;

    public CameraControllerTemp cameraController;   // Inspector에서 연결
    public FlashController flashController;     // Inspector에서 연결

    private float timer = 0f;
    private int currentIndex = 0;

    private Vector3[] activePath;   // 현재 사용하는 경로
    private bool useLeft = true;    // 왼쪽에서 오는 괴물인지
    private bool isErased = false;  // 현재 사라진 상태인지
    private bool reachedEnd = false; // 끝까지 도달했는가
    private float elapsedTimeAtEnd = 0f;

    public Animator targetAnimator; // 애니메이션 파라미터 연결

    void Start()
    {
        SetNewPath(); // 왼쪽/오른쪽 경로 선택 및 위치 초기화
        transform.position = activePath[0];
    }

    void Update()
    {
        if (isErased) return;

        timer += Time.deltaTime;

        if (timer >= teleportInterval)
        {
            if (!CanMoveTowardsPlayer())
                return;

            timer = 0f;
            MoveToNextPoint();
        }

        // ▶ 섬광에 맞았는지 확인
        if (IsInSightAndFlash() && flashController.IsBlasting())
        {
            StartCoroutine(EraseAndRespawn());
        }

        // ▶ 마지막 위치 도달 후 생존 1초 체크
        if (reachedEnd)
        {
            elapsedTimeAtEnd += Time.deltaTime;
            if (elapsedTimeAtEnd >= 1f)
            {
                targetAnimator.SetBool("gameOver", true); // 애니메이터에 게임오버 전달
                SceneManager.LoadScene("GameOver");
                targetAnimator.SetBool("gameOver", false); // 초기화
            }
        }
    }


    void MoveToNextPoint()
    {
        currentIndex++;

        if (currentIndex < activePath.Length)
        {
            transform.position = activePath[currentIndex];
        }
        else
        {
            currentIndex = activePath.Length - 1;
            transform.position = activePath[currentIndex];
            reachedEnd = true;  // 마지막 위치에 도달!
            elapsedTimeAtEnd = 0f;
        }
    }


    bool CanMoveTowardsPlayer()
    {
        if (cameraController == null || flashController == null)
            return true;

        if (!flashController.flashLight.enabled)
            return true;

        if (useLeft && cameraController.IsLookingLeft)
            return false;

        if (!useLeft && cameraController.IsLookingRight)
            return false;

        return true;
    }

    bool IsInSightAndFlash()
    {
        if (!flashController.flashLight.enabled)
            return false;

        if (useLeft && cameraController.IsLookingLeft)
            return true;

        if (!useLeft && cameraController.IsLookingRight)
            return true;

        return false;
    }

    IEnumerator EraseAndRespawn()
    {
        isErased = true;
        reachedEnd = false;
        elapsedTimeAtEnd = 0f;

        transform.position = new Vector3(9999, 9999, 9999);

        float waitTime = Random.Range(respawnMinTime, respawnMaxTime);
        yield return new WaitForSeconds(waitTime);

        SetNewPath();
        transform.position = activePath[0];
        currentIndex = 0;
        timer = 0f;

        isErased = false;
    }


    void SetNewPath()
    {
        Vector3[] leftPositions = {
            new Vector3(-16.755f, 0.454f, 2.9f),
            new Vector3(-13.26f, 0.454f, -1f),
            new Vector3(-9.46f, 0.454f, 0.31f),
            new Vector3(-6.19f, 0.454f, 1.23f),
            new Vector3(-3.57f, 0.454f, 1.23f),
            new Vector3(-1.58f, 0.454f, 1.63f)
        };

        Vector3[] rightPositions = {
            new Vector3(21.67f, 0.454f, -1.326f),
            new Vector3(17.147f, 0.454f, 1.01f),
            new Vector3(13.783f, 0.454f, 1.01f),
            new Vector3(9.517f, 0.454f, -1.289f),
            new Vector3(6.374f, 0.454f, 1.29f),
            new Vector3(1.987f, 0.454f, 1.387f)
        };

        useLeft = Random.value < 0.5f;
        activePath = useLeft ? leftPositions : rightPositions;
    }
}
