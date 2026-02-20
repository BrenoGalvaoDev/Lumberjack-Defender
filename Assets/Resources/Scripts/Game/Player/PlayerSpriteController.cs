using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpriteController : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Flip(int i)
    {
        spriteRenderer.flipX = i < 0 ? true : i > 0 ? false : spriteRenderer.flipX;
    }
}
