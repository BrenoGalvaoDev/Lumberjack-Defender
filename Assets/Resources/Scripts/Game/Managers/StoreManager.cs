using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public interface IUpgradeable
{
    void ApplyUpgrade(EffectType type, float value);
}

public class StoreManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] PlayerResources playerResources;
    [SerializeField] UpgradeData[] availableUpgrades; // ← Array de assets!

    [Header("Targets")]
    [SerializeField] PlayerAttack playerAttack;
    [SerializeField] PlayerLife playerLife;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GateManager gateManager;
    [SerializeField] Tower towerRight;
    [SerializeField] Tower towerLeft;

    [Header("Global")]
    public UnityAction<bool> StorePanel;
    public UnityAction noMoney;
    public UnityAction updateCostEvent;

    Dictionary<UpgradeTarget, IUpgradeable> targets = new();

    /// <summary>
    /// Called by Button in UI
    /// </summary>
    /// <param name="upgrade"></param>
    public void PurchaseUpgrade(UpgradeData upgrade)
    {
        int currentCost = upgrade.baseCost;

        if (!CanAfford(upgrade, currentCost))
        {
            noMoney?.Invoke();
            return;
        }

        SpendResource(upgrade, currentCost);
        ApplyUpgrade(upgrade);

        // Próximo nível
        upgrade.baseCost *= upgrade.costMultiplier;
        upgrade.maxUpdates--;

        updateCostEvent?.Invoke();
    }

    bool CanAfford(UpgradeData upgrade, int cost)
    {
        return upgrade.costType switch
        {
            ResourceType.Wood => playerResources.Wood >= cost,
            ResourceType.Coin => playerResources.Coin >= cost,
            _ => false
        };
    }

    void SpendResource(UpgradeData upgrade, int cost)
    {
        switch (upgrade.costType)
        {
            case ResourceType.Wood: playerResources.SpendWood(cost); break;
            case ResourceType.Coin: playerResources.SpendCoins(cost); break;
        }
    }

    void ApplyUpgrade(UpgradeData upgrade)
    {
        var target = GetTarget(upgrade.target, upgrade.towerSide);
        if (target == null) return;

        target.ApplyUpgrade(upgrade.effectType, upgrade.effectValue);
    }

    IUpgradeable GetTarget(UpgradeTarget targetType, TowerSide side)
    {
        return targetType switch
        {
            UpgradeTarget.PlayerDamage => playerAttack,
            UpgradeTarget.PlayerLife => playerLife,
            UpgradeTarget.PlayerMovement => playerMovement,
            UpgradeTarget.Gate => gateManager,
            UpgradeTarget.Tower when side == TowerSide.Right => towerRight,
            UpgradeTarget.Tower when side == TowerSide.Left => towerLeft,
            _ => null
        };
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            StorePanel?.Invoke(true);
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            StorePanel?.Invoke(false);
    }
}
