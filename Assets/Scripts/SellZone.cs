using UnityEngine;
using UnityEngine.InputSystem;

public class SellZone : MonoBehaviour
{
    private Backpack backpack;
    private Wallet wallet;

    void Update()
    {
        if (backpack == null || Keyboard.current == null)
            return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
            Sell();
    }

    void Sell()
    {
        if (backpack.Count == 0)
        {
            HUD.ShowMessage("Backpack is empty");
            return;
        }

        int earned = backpack.Empty();
        wallet.Add(earned);
        HUD.ShowMessage("Sold for $" + earned);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Backpack playerBackpack = other.GetComponent<Backpack>();

        if (playerBackpack == null)
            return;

        backpack = playerBackpack;
        wallet = other.GetComponent<Wallet>();
        HUD.ShowPrompt("Press E to sell");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Backpack>() != backpack)
            return;

        backpack = null;
        wallet = null;
        HUD.ShowPrompt("");
    }
}
