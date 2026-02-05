using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Araba Hareket Ayarlarý")]
    public FixedJoystick joystick;
    public float speed = 10f;
    public float turnSpeed = 50f;

    private bool isControlled = false;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        EnableControl(false); // Baþlangýçta araba kontrolü kapalý
    }

    void Update()
    {
        if (isControlled)
        {
            MoveCar();
        }
    }

    private void MoveCar()
    {
        float move = joystick.Vertical * speed * Time.deltaTime;
        float turn = joystick.Horizontal * turnSpeed * Time.deltaTime;

        transform.Translate(0, 0, move);
        transform.Rotate(0, turn, 0);
    }

    public void EnableControl(bool state)
    {
        isControlled = state;
        rb.isKinematic = state; // Fiziksel hareketi engelle veya aktif et
    }
}
