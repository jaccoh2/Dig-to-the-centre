using UnityEngine;

public enum UpgradeType
{
    BackpackSize,
    MiningSpeed,
    PickaxeStrength,
    WalkSpeed,
    JumpHeight,
    OreValue,
    DoubleOre,
    Jetpack,
    Lamp,
    Teleport
}

[System.Serializable]
public class Upgrade
{
    public string name;
    public string description;
    public UpgradeType type;
    public int baseCost;
    public float costMultiplier = 1.8f;
    public int maxLevel = 5;
    [HideInInspector] public int level;

    public bool IsMaxed => level >= maxLevel;
    public int Cost => Mathf.RoundToInt(baseCost * Mathf.Pow(costMultiplier, level));
}
