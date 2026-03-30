using UnityEngine;
using UnityEngine.InputSystem;

public class Pelota : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody rb;
    public InputActionAsset inputActions;

    public float launchForce = 500f;
    public float rotationSpeed = 100f;

    private InputAction move;
    private InputAction jump;

    private Vector3 startPos;
    private Quaternion startRot;

    private bool launched = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        move = inputActions.FindAction("Move");
        jump = inputActions.FindAction("Jump");

        startPos = transform.position;
        startRot = transform.rotation;
    }

    void OnEnable()
    {
        move.Enable();
        jump.Enable();
    }

    void OnDisable()
    {
        move.Disable();
        jump.Disable();
    }

    void Update()
    {
        //Rotacion
        if (!launched)
        {
            float h = move.ReadValue<Vector2>().x;
            transform.Rotate(Vector3.up * h * rotationSpeed * Time.deltaTime);
        }

        //Lanzar
        if (jump.triggered && !launched)
        {
            rb.AddForce(transform.forward * launchForce, ForceMode.Impulse);
            launched = true;
        }

        //Reset
        if (transform.position.y < -2f)
        {
            ResetBall();
        }
    }

    void ResetBall()
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = startPos;
        transform.rotation = startRot;

        launched = false;
    }

    //Colision
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pin"))
        {
            Debug.Log("Golpe");
        }
    }
}
