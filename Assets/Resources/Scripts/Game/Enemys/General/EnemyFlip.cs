using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFlip : MonoBehaviour
{
    SpriteRenderer spriteRenderer;

    private void Awake()
    {
        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();
    }
    public void Flip(float value)
    {
        spriteRenderer.flipX = value > 0 ? false : value < 0? true : spriteRenderer.flipX;
    }
}
