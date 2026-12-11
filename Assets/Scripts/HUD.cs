using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    public static HUD instance;

    public TMP_Text statsText;
    public TMP_Text messageText;
    public TMP_Text promptText;
    public Backpack backpack;
    public Wallet wallet;
    public Transform player;
    public Transform surface;

    private float messageTimer;

    void Awake()
    {
        instance = this;
        messageText.text = "";
        promptText.text = "";
    }

    void Update()
    {
        int depth = Mathf.Max(0, Mathf.FloorToInt(surface.position.y - player.position.y));
        statsText.text = "$" + wallet.money + "\nBackpack " + backpack.Count + "/" + backpack.capacity + "\nDepth " + depth + "m";

        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;

            if (messageTimer <= 0f)
                messageText.text = "";
        }
    }

    public static void ShowMessage(string message)
    {
        if (instance == null)
            return;

        instance.messageText.text = message;
        instance.messageTimer = 2f;
    }

    public static void ShowPrompt(string prompt)
    {
        if (instance == null)
            return;

        instance.promptText.text = prompt;
    }
}
