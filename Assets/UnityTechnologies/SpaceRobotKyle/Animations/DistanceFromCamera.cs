using UnityEngine;

public class DistanceFromCamera : MonoBehaviour
{
    public Transform target;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (target == null) return;

        float distance = Vector3.Distance(transform.position, target.position);
        anim.SetFloat("distance", distance);
    }
}
