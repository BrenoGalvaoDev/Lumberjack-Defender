using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GateManager : MonoBehaviour, IUpgradeable
{
    [Header("Components")]
    [SerializeField] Animator animators;
    [SerializeField] GateLife gateLife;

    public UnityAction onGateDestroyed;
    public UnityAction<float> updateGateLife;
    public UnityAction<float> restoreGateLife;


    private void OnEnable()
    {
        gateLife.onDestroyed += GateDestroyed;
    }
    private void OnDisable()
    {
        gateLife.onDestroyed -= GateDestroyed;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            OpenGate();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Player"))
        {
            CloseGate();
        }
    }

    #region PUBLIC API

    void GateDestroyed()
    {
        //To Do
        onGateDestroyed?.Invoke();
    }

    public void ApplyUpgrade(EffectType type, float value)
    {
        if (type != EffectType.Life) return;

        updateGateLife?.Invoke(value);
    }

    //called by player
    public void RestoreGateLife(float rest)
    {
        restoreGateLife?.Invoke(rest);
    }

    #endregion

    void OpenGate()
    {
        animators.SetTrigger("Open");
    }
    void CloseGate()
    {
        animators.SetTrigger("Close");
    }
}
