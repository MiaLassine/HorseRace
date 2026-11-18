using UnityEditor.Build;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody rbPlayer;
    [SerializeField] private float speed = 3.0f;

    void FixedUpdate()
    {
        rbPlayer.AddForce(0.0f, 0.0f, Time.fixedDeltaTime * speed);

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rbPlayer.AddForce(-5.0f, 0.0f, 0.0f, ForceMode.VelocityChange);
        }

        if(Input.GetKey(KeyCode.RightArrow))
        {
            rbPlayer.AddForce(5.0f, 0.0f, 0.0f, ForceMode.VelocityChange);
        }
    }
}
