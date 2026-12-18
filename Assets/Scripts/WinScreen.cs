using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinScreen : MonoBehaviour
{
    private static bool shown;

    public static void Show()
    {
        if (shown)
            return;

        shown = true;
        new GameObject("WinScreen").AddComponent<WinScreen>().Build();
        Time.timeScale = 0f;
    }

    void Build()
    {
        DayManager dayManager = FindFirstObjectByType<DayManager>();
        Wallet wallet = FindFirstObjectByType<Wallet>();
        int day = dayManager != null ? dayManager.Day : 1;
        int money = wallet != null ? wallet.money : 0;

        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        gameObject.AddComponent<GraphicRaycaster>();

        Image background = CreateChild("Background").AddComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.85f);
        Stretch(background.rectTransform);

        TMP_Text text = CreateChild("Text").AddComponent<TextMeshProUGUI>();
        text.alignment = TextAlignmentOptions.Center;
        text.fontSize = 60;
        text.text = "<color=#FF7A1A>You reached the centre of the earth!</color>\n\n" +
                    "<size=40>It took you " + day + (day == 1 ? " day" : " days") + "\n" +
                    "Money left: $" + money + "</size>";
        Stretch(text.rectTransform);
        text.rectTransform.offsetMin = new Vector2(0, 200);

        CreateButton("Play again", new Vector2(-160, -200), () =>
        {
            shown = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        });

        CreateButton("Quit", new Vector2(160, -200), Application.Quit);
    }

    GameObject CreateChild(string name)
    {
        GameObject child = new GameObject(name, typeof(RectTransform));
        child.transform.SetParent(transform, false);
        return child;
    }

    void CreateButton(string label, Vector2 position, UnityEngine.Events.UnityAction onClick)
    {
        GameObject buttonObject = CreateChild(label);
        Image image = buttonObject.AddComponent<Image>();
        image.color = new Color(1f, 0.48f, 0.1f);
        Button button = buttonObject.AddComponent<Button>();
        button.onClick.AddListener(onClick);

        RectTransform rect = image.rectTransform;
        rect.sizeDelta = new Vector2(260, 80);
        rect.anchoredPosition = position;

        TMP_Text text = new GameObject("Label", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        text.transform.SetParent(buttonObject.transform, false);
        text.text = label;
        text.fontSize = 36;
        text.color = Color.black;
        text.alignment = TextAlignmentOptions.Center;
        Stretch(text.rectTransform);
    }

    void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
