using UnityEngine;

[CreateAssetMenu(fileName = "NewUpgrade", menuName = "Store/Upgrade")]
public class UpgradeData : ScriptableObject
{
    [Header("Upgrade Info")]
    public string upgradeName;
    public Sprite icon;
    public string description;

    [Header("Cost")]
    public ResourceType costType; // Wood/Coin enum
    public int baseCost;
    public int costMultiplier = 2;

    [Header("Target")]
    public UpgradeTarget target; // Player/Gate/TowerR/TowerL enum
    public TowerSide towerSide; // Left/Right (se Tower)

    [Header("Effect")]

    public EffectType effectType; // Damage/AttackSpeed/Range/Life
    public float effectValue;
    public int maxUpdates;
}

public enum ResourceType { Wood, Coin }
public enum UpgradeTarget { PlayerDamage, PlayerLife, PlayerMovement, Gate, Tower } // trocar isso depois para o player manager
public enum TowerSide { Left, Right }
public enum EffectType { Damage, AttackSpeed, Range, Life, MovementSpeed}
