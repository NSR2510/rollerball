using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;

public class BallController : MonoBehaviour
{
    public float ballSpeed; 
    private Rigidbody rb;
    private float xInput, zInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void OnMove(InputValue movementValue)
    {
        Vector2 v = movementValue.Get<Vector2>();
        xInput = v.x;
        zInput = v.y;
    }

    void FixedUpdate()
    {
        Vector3 movement = new Vector3(xInput, 0f, zInput);
        rb.AddForce(movement * ballSpeed);
    }
}
