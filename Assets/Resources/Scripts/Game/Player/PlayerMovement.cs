using PinePie.SimpleJoystick;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour, IUpgradeable
{
    //script vai movimentar o jogador usando o input system da unity
    //recebe inputs externos para para de se mover quando necessario ( ex: menus abertos, cutscenes, etc)


    #region Components
    [Header("Components")]
    [SerializeField] Rigidbody2D rb;
    [SerializeField] GameManager gameManager;
    [SerializeField] PlayerSpriteController spriteController;
    [SerializeField] PlayerAttack playerAttack;
    [SerializeField] PlayerAnimation playerAnimation;
    [SerializeField] JoystickController joystickController;

    [Header("Settings")]
    [SerializeField] float movementSpeed = 5f;



    bool isPaused;
    Vector2 movementInput, startTouchPosition;
    #endregion

    #region Events

    private void OnEnable()
    {
        gameManager.onPauseGame += IsMovementPaused;
    }
    private void OnDisable()
    {
        gameManager.onPauseGame -= IsMovementPaused;
    }


    #endregion

    #region Unity Methods

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }
    }


    private void FixedUpdate()
    {
        Move();
    }
    #endregion

    #region Movement Methods

    void Move()
    {
        if(isPaused) return;

        rb.velocity = joystickController.InputDirection * movementSpeed;
        playerAnimation.SetMove(rb.velocity.sqrMagnitude > 0.01f ? 1 : 0);
        spriteController.Flip((int)rb.velocity.x);
    }
     
    #endregion

    #region Input Methods
    public void SetMovementInput(InputAction.CallbackContext value)
    {
        if(value.performed) movementInput = value.ReadValue<Vector2>();
    }

    #endregion

    #region External Dependencies

    public void IsMovementPaused(bool value)
    {
        isPaused = value;
    }

    public void ApplyUpgrade(EffectType type, float value)
    {
        UpdateMovementSpeed(value);
    }

    public void UpdateMovementSpeed(float update)
    {
        movementSpeed += update;
    }
    #endregion
}
