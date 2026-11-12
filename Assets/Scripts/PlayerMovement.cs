using UnityEngine;
using UnityEditor.Build;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] private Rigidbody rbPlayer;
    [SerializeField] private float speed = 3.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    void Update()
    {
        if(Input.GetKey(KeyCode.LeftArrow))
        {
            rbPlayer.AddForce(-10, 0.0f, 0.0f);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            rbPlayer.AddForce(10, 0.0f, 0.0f);
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        rbPlayer.AddForce(0.0f, 0.0f, speed);
    }
}
