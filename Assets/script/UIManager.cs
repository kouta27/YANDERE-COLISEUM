using System.Collections;
using System.Collections.Generic;
using Photon.Pun;
using Photon.Realtime;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform handPanel;
    public Transform yandereZone;
    public Transform menheraZone;
    public Transform yukimaruZone;
    public Sprite backSideImage;

    // 追加
    private PlayerManager currentPlayer;

    // 自分の手札表示（PlayerManager player を渡して呼ぶ）
    public void ShowHand(PlayerManager player)
    {
        currentPlayer = player; // メンヘラ配置時に参照するため保持

        foreach (Transform child in handPanel) Destroy(child.gameObject);

        foreach (Card card in player.hand)
        {
            GameObject cardObj = Instantiate(cardPrefab, handPanel);
            // 自分の手札なので isInHand = true, isOwner = true
            cardObj.GetComponent<CardUI>().SetCard(card, true, backSideImage, true);

            cardObj.GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() =>
            {
                // 通常のカード配置（メンヘラ以外）
                if (card.cardType != CardType.Menhera)
                {
                    player.PlaceCard(card);

                    PhotonView pv = FindObjectOfType<NetworkManager>().GetComponent<PhotonView>();
                    pv.RPC("PlaceCardRPC", RpcTarget.Others, card.cardName, (int)card.cardType, 0);

                    Zone targetZone = null;
                    switch (card.cardType)
                    {
                        case CardType.Yandere: targetZone = yandereZone.GetComponent<Zone>(); break;
                        case CardType.Menhera: targetZone = menheraZone.GetComponent<Zone>(); break;
                        case CardType.Yukimaru: targetZone = yukimaruZone.GetComponent<Zone>(); break;
                    }

                    if (targetZone != null)
                    {
                        GameObject placed = Instantiate(cardPrefab);
                        placed.GetComponent<CardUI>().SetCard(card, false, backSideImage, true);
                        targetZone.AddCard(placed);
                    }

                    Destroy(cardObj);
                }
                else
                {
                    Debug.Log("メンヘラカードはボタンで表か裏かを選んでください");
                }
            });
        }
    }

    // 相手の手札は枚数だけ裏表示
    public void ShowOpponentHand(int count)
    {
        foreach (Transform child in handPanel) Destroy(child.gameObject);

        for (int i = 0; i < count; i++)
        {
            GameObject cardObj = Instantiate(cardPrefab, handPanel);
            // owner = false, isInHand = true（相手の手札なので裏表示）
            cardObj.GetComponent<CardUI>().SetCard(new Card() { cardName = "back" }, true, backSideImage, false);
        }
    }

    // メンヘラカードを表で配置
    public void OnPlaceMenheraFace()
    {
        if (currentPlayer == null) return;
        Card card = currentPlayer.hand.Find(c => c.cardType == CardType.Menhera);
        if (card != null)
        {
            currentPlayer.PlaceMenheraCard(card, false); // 表
        }
    }

    // メンヘラカードを裏で配置
    public void OnPlaceMenheraBack()
    {
        if (currentPlayer == null) return;
        Card card = currentPlayer.hand.Find(c => c.cardType == CardType.Menhera);
        if (card != null)
        {
            currentPlayer.PlaceMenheraCard(card, true); // 裏
        }
    }
}

