using UnityEngine;

public class DayManager : MonoBehaviour
{
    public MineGenerator mine;
    public Backpack backpack;
    public Wallet wallet;
    public PlayerAbilities player;

    public int Day { get; private set; } = 1;

    private int moneyAtStart;

    void Start()
    {
        moneyAtStart = wallet.money;
    }

    public void EndDay()
    {
        wallet.Add(backpack.Empty());

        int profit = wallet.money - moneyAtStart;
        HUD.ShowMessage("Day " + Day + " done! Profit: $" + profit, 4f);

        Day++;
        moneyAtStart = wallet.money;

        mine.Generate();
        player.ReturnHome();
    }
}
