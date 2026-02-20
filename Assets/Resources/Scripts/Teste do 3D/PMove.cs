using PinePie.SimpleJoystick;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PMove : MonoBehaviour
{
    public JoystickController _jCont;
    public Rigidbody _rb;
    public float moveSpeed = 5f;

    Vector2 movementInput;

    void Update()
    {
        movementInput = _jCont.InputDirection * moveSpeed;
        _rb.velocity = new Vector3(movementInput.x, _rb.velocity.y, movementInput.y);
    }
}
