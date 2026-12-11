using UnityEngine;

public class Backpack : MonoBehaviour
{
    public int capacity = 10;
    public float valueMultiplier = 1f;

    public int Count { get; private set; }
    public int Value { get; private set; }

    public bool IsFull => Count >= capacity;

    public void Add(OreType ore)
    {
        Count++;
        Value += ore.value;
    }

    public int Empty()
    {
        int total = Mathf.RoundToInt(Value * valueMultiplier);
        Count = 0;
        Value = 0;
        return total;
    }
}
