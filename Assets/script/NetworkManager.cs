using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;
using Photon.Realtime;

public class NetworkManager : MonoBehaviourPunCallbacks
{
    public string friendRoomName = "FriendRoom123";

    public void ConnectToServer()
    {
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        Debug.Log("サーバー接続成功");
        PhotonNetwork.JoinOrCreateRoom(friendRoomName, new RoomOptions { MaxPlayers = 2 }, TypedLobby.Default);
    }

    public override void OnJoinedRoom()
    {
        Debug.Log("ルーム参加完了：" + friendRoomName);
    }

    /// <summary>
    /// 相手の画面でもカードを配置する RPC
    /// </summary>
    /// <param name="cardName">カード名</param>
    /// <param name="zone">カードタイプ（Yandere, Menhera, Yukimaru）</param>
    /// <param name="isFaceDown">配置時の裏向きかどうか</param>
    [PunRPC]
    public void PlaceCardRPC(string cardName, int zone, bool isFaceDown)
    {
        // ローカルの GameManager でカードデータを探す
        Card found = GameManager.Instance.deckManager.fullDeck.Find(c => c.cardName == cardName);
        if (found == null)
        {
            Debug.LogWarning("PlaceCardRPC: カードが見つかりません: " + cardName);
            return;
        }

        // 受信側では、このカードは相手（opponent）が置いたカードとして扱う
        PlayerManager targetOwner = GameManager.Instance.opponent;

        // 配置時の表裏を反映
        found.isFaceDown = isFaceDown;

        // データ側に追加
        switch ((CardType)zone)
        {
            case CardType.Yandere:
                targetOwner.yandereZone.Add(found);
                break;
            case CardType.Menhera:
                targetOwner.menheraZone.Add(found);
                break;
            case CardType.Yukimaru:
                targetOwner.yukimaruZone.Add(found);
                break;
        }

        // UI にカードを生成（相手カードなので owner=false、フィールド表示は isInHand=false）
        Transform zoneTransform = null;
        switch ((CardType)zone)
        {
            case CardType.Yandere: zoneTransform = targetOwner.yandereZoneTransform; break;
            case CardType.Menhera: zoneTransform = targetOwner.menheraZoneTransform; break;
            case CardType.Yukimaru: zoneTransform = targetOwner.yukimaruZoneTransform; break;
        }

        if (zoneTransform != null)
        {
            GameObject placed = Instantiate(FindObjectOfType<UIManager>().cardPrefab, zoneTransform);
            placed.GetComponent<CardUI>().SetCard(found, false, GameManager.Instance.backSideImage, false);
        }
    }

    /// <summary>
    /// 他クライアントに RPC を送信してカード配置
    /// </summary>
    public void SendPlaceCard(string cardName, int zone, bool isFaceDown)
    {
        photonView.RPC("PlaceCardRPC", RpcTarget.Others, cardName, zone, isFaceDown);
    }

    /// <summary>
    /// 他クライアントに「裏→表にしたよ」を通知
    /// 受信側は自分のフィールド上の該当カードを表にする
    /// </summary>
    /// <param name="cardName">めくるカードの名前</param>
    [PunRPC]
    public void FlipCardRPC(string cardName)
    {
        // ローカルのメンヘラゾーンから対象カードを探す
        Card card = GameManager.Instance.player.menheraZone.Find(c => c.cardName == cardName);
        if (card == null)
        {
            Debug.LogWarning("FlipCardRPC: ローカルのメンヘラゾーンにカードが見つかりません: " + cardName);
            return;
        }

        card.isFaceDown = false;

        // UI 側も更新
        Transform t = GameManager.Instance.player.menheraZoneTransform;
        if (t != null)
        {
            foreach (Transform child in t)
            {
                CardUI ui = child.GetComponent<CardUI>();
                if (ui != null && ui.cardData != null && ui.cardData.cardName == cardName)
                {
                    ui.FlipToFace();
                    break;
                }
            }
        }
    }

    /// <summary>
    /// 自分のカードを配置したときに相手に同期する便利関数
    /// </summary>
    public void SendPlaceCard(Card card, CardType zoneType)
    {
        photonView.RPC("PlaceCardRPC", RpcTarget.Others, card.cardName, (int)zoneType, card.isFaceDown);
    }

    /// <summary>
    /// 自分がカードを裏→表にしたときに相手に同期する便利関数
    /// </summary>
    public void SendFlipCard(Card card)
    {
        photonView.RPC("FlipCardRPC", RpcTarget.Others, card.cardName);
    }
    /// <summary>
    /// 他クライアントにカードを墓地に送ることを通知
    /// </summary>
    [PunRPC]
    public void MoveToDiscardRPC(string cardName, int owner) // owner=0:自分,1:相手
    {
        Card card = GameManager.Instance.deckManager.fullDeck.Find(c => c.cardName == cardName);
        if (card == null)
        {
            Debug.LogWarning("MoveToDiscardRPC: カードが見つかりません: " + cardName);
            return;
        }

        PlayerManager playerOwner = (owner == 0) ? GameManager.Instance.player : GameManager.Instance.opponent;
        playerOwner.discardZone.Add(card);

        // UIに反映
        GameObject go = Instantiate(GameManager.Instance.cardPrefab, GameManager.Instance.discardZone);
        go.GetComponent<CardUI>().SetCard(card, true, GameManager.Instance.backSideImage, false);
    }

    // GameManager から呼ぶ便利関数
    public void SendMoveToDiscard(Card card)
    {
        int owner = (GameManager.Instance.player.discardZone.Contains(card)) ? 0 : 1;
        photonView.RPC("MoveToDiscardRPC", RpcTarget.Others, card.cardName, owner);
    }
}
