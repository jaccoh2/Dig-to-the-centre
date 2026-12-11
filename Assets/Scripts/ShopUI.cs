using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    public UpgradeManager upgradeManager;
    public GameObject panel;
    public Transform list;
    public Button rowTemplate;

    private List<Button> rows = new List<Button>();

    void Start()
    {
        foreach (Upgrade upgrade in upgradeManager.upgrades)
        {
            Button row = Instantiate(rowTemplate, list);
            row.gameObject.SetActive(true);

            Upgrade current = upgrade;
            row.onClick.AddListener(() => Buy(current));
            rows.Add(row);
        }

        rowTemplate.gameObject.SetActive(false);
        panel.SetActive(false);
    }

    void Buy(Upgrade upgrade)
    {
        if (upgradeManager.TryBuy(upgrade))
            HUD.ShowMessage(upgrade.name + " upgraded!");
        else if (upgrade.IsMaxed)
            HUD.ShowMessage("Already maxed");
        else
            HUD.ShowMessage("Not enough money");

        Refresh();
    }

    void Refresh()
    {
        for (int i = 0; i < rows.Count; i++)
        {
            Upgrade upgrade = upgradeManager.upgrades[i];
            string cost = upgrade.IsMaxed ? "MAX" : "$" + upgrade.Cost;

            rows[i].GetComponentInChildren<TMP_Text>().text =
                upgrade.name + "  Lv " + upgrade.level + "/" + upgrade.maxLevel + "  -  " + cost +
                "\n<size=70%>" + upgrade.description + "</size>";

            rows[i].interactable = !upgrade.IsMaxed;
        }
    }

    public void Toggle()
    {
        panel.SetActive(!panel.activeSelf);

        if (panel.activeSelf)
            Refresh();
    }
}
