using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;

public class DeckCreateManager : MonoBehaviour
{
    public Transform cardListArea;          // カード選択UIを並べる場所（ScrollViewのContentなど）
    public GameObject cardOptionPrefab;     // 1枚分のカード選択UIプレハブ
    public Text selectedCountText;          // 選択数表示テキスト

    [Header("全カードデータ (Inspectorで登録)")]
    public List<CardData> allCardData;      // Inspectorで登録済みのカードアセット

    private List<CardOptionUI> selectedCards = new List<CardOptionUI>();

    // 制限
    private const int MaxYandere = 6;
    private const int MaxMenhera = 6;
    private const int MaxYukimaru = 3;

    void Start()
    {
        // Inspectorで登録したCardDataを使ってUI生成
        foreach (CardData card in allCardData)
        {
            GameObject option = Instantiate(cardOptionPrefab, cardListArea);
            option.GetComponent<CardOptionUI>().Setup(card.cardName, card.cardType, this);
        }

        UpdateCountText();
    }

    public bool TrySelectCard(CardOptionUI option)
    {
        // 同名カードは1枚まで（ゆきまる以外）
        if (option.cardType != CardType.Yukimaru &&
            selectedCards.Any(c => c.cardName == option.cardName))
        {
            Debug.Log("同名カードは1枚まで");
            return false;
        }

        // 枚数制限
        int countY = selectedCards.Count(c => c.cardType == CardType.Yandere);
        int countM = selectedCards.Count(c => c.cardType == CardType.Menhera);
        int countU = selectedCards.Count(c => c.cardType == CardType.Yukimaru);

        if (option.cardType == CardType.Yandere && countY >= MaxYandere) return false;
        if (option.cardType == CardType.Menhera && countM >= MaxMenhera) return false;
        if (option.cardType == CardType.Yukimaru && countU >= MaxYukimaru) return false;

        if (selectedCards.Count >= 15) return false;

        selectedCards.Add(option);
        UpdateCountText();
        return true;
    }

    public void DeselectCard(CardOptionUI option)
    {
        selectedCards.Remove(option);
        UpdateCountText();
    }

    private void UpdateCountText()
    {
        selectedCountText.text = $"現在の選択数: {selectedCards.Count}/15";
    }

    public void SaveDeck()
    {
        if (selectedCards.Count != 15) return;

        List<string> deckList = selectedCards.Select(c => c.cardName).ToList();

        // 保存（PlayerPrefsを使用）
        PlayerPrefs.SetString("MyDeck", string.Join(",", deckList));
        PlayerPrefs.Save();
        Debug.Log("デッキを保存しました: " + string.Join(",", deckList));
    }

}
