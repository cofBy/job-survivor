using UnityEngine;

public class enemy : MonoBehaviour
{
    [Header("movement")]
    public float speed;
    Transform target;
    public CharacterController controller;

    void Start()
    {
        target = FindAnyObjectByType<player>().transform;
    }

    void Update()
    {
        Vector3 dir = (target.position - transform.position).normalized;
        controller.Move(dir * Time.deltaTime * speed);
    }
}
