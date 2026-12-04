using UnityEngine;

public class FlyingScript : MonoBehaviour
{
    public float maxVerticalSpeed = 2.0f;

    private Rigidbody2D rbPlayer;

    void Start()
    {
        rbPlayer = GetComponent<Rigidbody2D>();
    }
    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            rbPlayer.linearVelocityY = maxVerticalSpeed;
        }
    }
}
