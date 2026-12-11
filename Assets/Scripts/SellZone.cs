using UnityEngine;

public class SellZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        Backpack backpack = other.GetComponent<Backpack>();
        Wallet wallet = other.GetComponent<Wallet>();

        if (backpack == null || wallet == null || backpack.Count == 0)
            return;

        int earned = backpack.Empty();
        wallet.Add(earned);
        HUD.ShowMessage("Sold for $" + earned);
    }
}
