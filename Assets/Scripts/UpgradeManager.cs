using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    public Upgrade[] upgrades;

    public Wallet wallet;
    public Backpack backpack;
    public PlayerMining mining;
    public PlayerMovementScript movement;
    public PlayerAbilities abilities;

    private int baseCapacity;
    private float baseMineSpeed;
    private float baseSpeed;
    private float baseJump;

    void Start()
    {
        baseCapacity = backpack.capacity;
        baseMineSpeed = mining.mineSpeed;
        baseSpeed = movement.speed;
        baseJump = movement.jumpForce;
        ApplyAll();
    }

    public bool TryBuy(Upgrade upgrade)
    {
        if (upgrade.IsMaxed || !wallet.Spend(upgrade.Cost))
            return false;

        upgrade.level++;
        ApplyAll();
        return true;
    }

    int Level(UpgradeType type)
    {
        foreach (Upgrade upgrade in upgrades)
        {
            if (upgrade.type == type)
                return upgrade.level;
        }

        return 0;
    }

    void ApplyAll()
    {
        backpack.capacity = baseCapacity + Level(UpgradeType.BackpackSize) * 5;
        backpack.valueMultiplier = 1f + Level(UpgradeType.OreValue) * 0.2f;

        mining.mineSpeed = baseMineSpeed * (1f + Level(UpgradeType.MiningSpeed) * 0.3f);
        mining.pickaxeLevel = 1 + Level(UpgradeType.PickaxeStrength);
        mining.doubleOreChance = Level(UpgradeType.DoubleOre) * 0.1f;

        movement.speed = baseSpeed + Level(UpgradeType.WalkSpeed);
        movement.jumpForce = baseJump + Level(UpgradeType.JumpHeight) * 1.5f;

        abilities.jetpackLevel = Level(UpgradeType.Jetpack);
        abilities.lampLevel = Level(UpgradeType.Lamp);
        abilities.canTeleport = Level(UpgradeType.Teleport) > 0;
    }
}
