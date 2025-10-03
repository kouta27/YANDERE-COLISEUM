using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public List<Card> hand = new List<Card>();
    public List<Card> deck = new List<Card>();

    public List<Card> yandereZone = new List<Card>();
    public List<Card> menheraZone = new List<Card>();
    public List<Card> yukimaruZone = new List<Card>();
    public List<Card> discardZone = new List<Card>();

    // UIゾーン用 Transform
    public Transform yandereZoneTransform;
    public Transform menheraZoneTransform;
    public Transform yukimaruZoneTransform;

    public List<Zone> yandereZoneSlots = new List<Zone>();   // ヤンデレカード用スロット
    public List<Zone> menheraZoneSlots = new List<Zone>();   // メンヘラカード用スロット
    public List<Zone> yukimaruZoneSlots = new List<Zone>();  // ゆきまるカード用スロット


    public void DrawInitialHand(DeckManager deck)
    {
        for (int i = 0; i < 5; i++)
        {
            Card card = deck.DrawCard();
            if (card != null) hand.Add(card);
        }
    }

    public void PlaceCard(Card card)
    {
        switch (card.cardType)
        {
            case CardType.Yandere: yandereZone.Add(card); break;
            case CardType.Menhera: menheraZone.Add(card); break;
            case CardType.Yukimaru: yukimaruZone.Add(card); break;
        }
        hand.Remove(card);
    }

    public void PlaceMenheraCard(Card card, bool faceDown)
    {
        card.isFaceDown = faceDown; // 表か裏かをセット
        menheraZone.Add(card);
        hand.Remove(card);

        // UIにも反映
        GameObject go = Instantiate(GameManager.Instance.cardPrefab, menheraZoneTransform);
        go.GetComponent<CardUI>().SetCard(card, true, GameManager.Instance.backSideImage);
    }
    public List<Card> GetDiscardZoneList()
    {
        return discardZone; // discardZone が List<Card> である前提
    }

}

