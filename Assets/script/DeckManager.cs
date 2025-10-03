using System.Collections;
using System.Collections.Generic;
using Photon.Realtime;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    public List<Card> fullDeck = new List<Card>();  // デッキ候補
    private List<Card> playerDeck = new List<Card>(); // プレイヤー用デッキ

    // デッキを作る（カード一覧からランダムで選ぶ）
    public void CreateDeck()
    {
        playerDeck.Clear();
        List<Card> tempList = new List<Card>(fullDeck);

        // 15枚を選ぶ
        for (int i = 0; i < 15; i++)
        {
            int index = Random.Range(0, tempList.Count);
            playerDeck.Add(tempList[index]);
            tempList.RemoveAt(index);
        }
    }

    // 山札からカードを1枚引く
    public Card DrawCard()
    {
        if (playerDeck.Count == 0) return null;
        Card drawn = playerDeck[0];
        playerDeck.RemoveAt(0);
        return drawn;
    }

    // デッキをシャッフル
    public void ShuffleDeck()
    {
        for (int i = 0; i < playerDeck.Count; i++)
        {
            Card temp = playerDeck[i];
            int rand = Random.Range(0, playerDeck.Count);
            playerDeck[i] = playerDeck[rand];
            playerDeck[rand] = temp;
        }
    }

}

