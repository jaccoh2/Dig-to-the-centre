using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMining : MonoBehaviour
{
    public MineGenerator mine;
    public float mineSpeed = 1f;
    public int pickaxeLevel = 1;
    public float reach = 0.6f;
    public float doubleOreChance;

    private Backpack backpack;
    private float warningCooldown;

    void Start()
    {
        backpack = GetComponent<Backpack>();
    }

    void Update()
    {
        warningCooldown -= Time.deltaTime;

        Vector2 direction = GetDirection();

        if (direction == Vector2.zero)
            return;

        Vector3Int pos = mine.mineTilemap.WorldToCell((Vector2)transform.position + direction * reach);
        MineCell cell = mine.GetCell(pos);

        if (cell == null)
            return;

        if (cell.hardness > pickaxeLevel)
        {
            Warn("Pickaxe too weak!");
            return;
        }

        if (cell.ore != null && backpack.IsFull)
        {
            Warn("Backpack full!");
            return;
        }

        cell.health -= mineSpeed * Time.deltaTime;

        if (cell.health > 0f)
            return;

        if (cell.ore != null)
        {
            backpack.Add(cell.ore);

            if (!backpack.IsFull && Random.value < doubleOreChance)
            {
                backpack.Add(cell.ore);
                HUD.ShowMessage("+2 " + cell.ore.name + "!");
            }
            else
            {
                HUD.ShowMessage("+1 " + cell.ore.name);
            }
        }

        mine.RemoveCell(pos);
    }

    void Warn(string message)
    {
        if (warningCooldown > 0f)
            return;

        HUD.ShowMessage(message);
        warningCooldown = 2f;
    }

    Vector2 GetDirection()
    {
        if (Keyboard.current == null)
            return Vector2.zero;

        if (Keyboard.current.sKey.isPressed)
            return Vector2.down;
        if (Keyboard.current.wKey.isPressed)
            return Vector2.up;
        if (Keyboard.current.aKey.isPressed)
            return Vector2.left;
        if (Keyboard.current.dKey.isPressed)
            return Vector2.right;

        return Vector2.zero;
    }
}
