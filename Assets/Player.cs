using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float horizontalInput;
    [SerializeField] private float verticalInput;
    private Vector3 _direction;
    [SerializeField] private Transform orientation;
    public Rigidbody rb;

    private float _rotationX;
    private float _rotationY;
    [SerializeField] private float mouseX;
    [SerializeField] private float mouseY;
    [SerializeField] private float sensitivity;
    public Transform cameraTransform;


    private void Start()
    {
        rb = GetComponent<Rigidbody>(); //makes sure there is a rigidbody on the player

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        MovePlayer();
        CamMovement();
    }

    private void CamMovement()
    {
        mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensitivity;
        mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensitivity;

        _rotationY += mouseX;
        _rotationX -= mouseY;

        _rotationX = Mathf.Clamp(_rotationX, -80f, 80f);

        cameraTransform.rotation = Quaternion.Euler(_rotationX, _rotationY, 0f);
        orientation.rotation = Quaternion.Euler(0f, _rotationY, 0f);

    }

    private void MovePlayer()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal"); // gets the A and D key as a value of 1 and -1
        verticalInput = Input.GetAxisRaw("Vertical");

        _direction = orientation.forward * verticalInput + orientation.right * horizontalInput;
        rb.AddForce(_direction.normalized * (speed * Time.deltaTime), ForceMode.Force);

        if (horizontalInput == 0 && verticalInput == 0)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
