using UnityEngine;

public class player : MonoBehaviour
{
    [Header("movement")]
    public CharacterController controller;
    Vector2 input;
    public float speed;
    public float mass;
    bool grounded;
    float gravityForce;
    public float jumpForce;
    public LayerMask groundMask;
    public float groundCheckLength;

    [Header("combat")]
    public GameObject slashPrefab;
    public float timePerSlash;
    float slashTimer;

    void Update()
    {
        if (grounded && Input.GetButtonDown("Jump"))
        {
            gravityForce = jumpForce;
            controller.Move(Vector3.up * 0.1f);
        }

        slashTimer -= Time.deltaTime;
        if (slashTimer < 0.0)
        {
            slashTimer = timePerSlash;
            GameObject slashInstance = Instantiate(slashPrefab, transform.position, Quaternion.Euler(90.0f, Mathf.Atan2(-input.y, input.x) * Mathf.Rad2Deg, 0.0f)); 
        }
    }
    void FixedUpdate()
    {
        input = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
        
        grounded = Physics.Raycast(transform.position, Vector3.down, groundCheckLength, groundMask);
        gravityForce = grounded ? 0.0f : gravityForce - mass * Time.deltaTime;

        controller.Move(new Vector3(input.x, gravityForce, input.y) * speed * Time.deltaTime);
    }
}
