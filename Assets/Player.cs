using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public float health = 100;
    public float maxSpeed = 100.0f;
    public float minSpeed = -50.0f;
    public float moveSpeed = 0.0f;
    public float acceleration = 100f;
    public float rotateAngle = 90.0f;
    public Vector3 position;

    private Rigidbody rb;
    // Start is called before the first frame update
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        Movement();
    }
    //Payer input controls
    private void Movement()
    {
        //Forward Movement
        if (Input.GetKey("w"))

            if (moveSpeed + acceleration * Time.deltaTime > maxSpeed)
                moveSpeed = maxSpeed;
            else
                moveSpeed += acceleration * Time.deltaTime;
        //Brake
        if (Input.GetKey("s"))
            if (moveSpeed - acceleration * Time.deltaTime < minSpeed)
                moveSpeed = minSpeed;
            else
                moveSpeed -= acceleration * Time.deltaTime;
        //Right Turn
        if (Input.GetKey("d"))
            transform.Rotate(0, rotateAngle * Time.deltaTime, 0, Space.Self);
        //Left Turn
        if (Input.GetKey("a"))
            transform.Rotate(0, -rotateAngle * Time.deltaTime, 0, Space.Self);
        //Natural Deceleration
        //if (moveSpeed > 0 || moveSpeed < 0)
        //    moveSpeed -= moveSpeed / 1.5f * Time.deltaTime;
        rb.linearVelocity += transform.forward * moveSpeed * Time.deltaTime; //Change to linear velocity
    }


}