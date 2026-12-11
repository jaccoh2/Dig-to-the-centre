using UnityEngine;

public class Wallet : MonoBehaviour
{
    public int money;

    public void Add(int amount)
    {
        money += amount;
    }

    public bool Spend(int amount)
    {
        if (money < amount)
            return false;

        money -= amount;
        return true;
    }
}
