using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardOptionUI : MonoBehaviour
{
    public Text cardNameText;
    public Toggle toggle;

    [HideInInspector] public string cardName;
    [HideInInspector] public CardType cardType;

    private DeckCreateManager manager;

    public void Setup(string name, CardType type, DeckCreateManager mgr)
    {
        cardName = name;
        cardType = type;
        cardNameText.text = name;
        manager = mgr;

        toggle.onValueChanged.AddListener(OnToggleChanged);
    }

    private void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            if (!manager.TrySelectCard(this))
                toggle.isOn = false; // 選択できなければ戻す
        }
        else
        {
            manager.DeselectCard(this);
        }
    }
}
