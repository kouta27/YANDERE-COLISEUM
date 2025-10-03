using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public PlayerManager player;
    public PlayerManager opponent;
    public Text resultText;         // Legacy Text（Inspectorで割り当て）
    public Transform discardZone;   // 墓地UI（Inspectorでセット）
    public GameObject cardPrefab;   // UIカードプレハブ
    public Sprite backSideImage;
    public int currentPlayer = 0;   // 0=自分,1=相手
    public PlayerManager[] players;  // Inspectorで自分と相手をドラッグして登録
    public DeckManager deckManager;
    public CardUI selectedAttackerUI;

    public Vector3 discardOffset = new Vector3(30f, 0, 0); // 右にずらすオフセット
    private int discardCount = 0;
    public Transform opponentHandTransform; // InspectorでOpponentHandを割り当て
    public float opponentCardOffsetX = 30f; // 横ずらしの幅
    public Transform playerHandTransform; // Inspectorで割り当て
    public float playerCardOffsetX = 50f; // 表面カードは少し広めにずらす
    public Card waitingForTargetFromKantaro; // 今、対象選択待ちかどうか
    public Card waitingForTargetFromItaro; // 今、対象選択待ちかどうか

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (PlayerPrefs.HasKey("MyDeck"))
        {
            string deckData = PlayerPrefs.GetString("MyDeck");
            List<string> deckList = deckData.Split(',').ToList();

            Debug.Log("使用するデッキ: " + string.Join(",", deckList));
            // ここで DeckManager に割り当ててバトルに使う
        }
    }


    // 自分のカードを配置（ローカル操作）
    public void PlayerPlaceCard(Card card)
    {
        if (!TurnManager.Instance.IsMyTurn()) return;

        // データ面でゾーンに配置
        player.PlaceCard(card);

        // UI面で表示
        PlaceCardUI(card, player, true);

        // 攻撃判定（ヤンデレのみ）
        if (card.cardType == CardType.Yandere)
        {
            if (opponent.menheraZone.Count > 0)
            {
                Card target = opponent.menheraZone[0];
                ResolveAttack(card, target, opponent.menheraZone);
            }
            else if (opponent.yukimaruZone.Count > 0)
            {
                Card target = opponent.yukimaruZone[0];
                ResolveAttack(card, target, opponent.yukimaruZone);
            }
        }

        // ターン終了
        TurnManager.Instance.EndTurn();

        // Photonで相手に通知
        PhotonView pv = FindObjectOfType<NetworkManager>().GetComponent<PhotonView>();
        pv.RPC("PlaceCardRPC", RpcTarget.Others, card.cardName, (int)card.cardType, card.isFaceDown);
    }

    private void PlaceCardUI(Card card, PlayerManager owner, bool ownerIsLocal)
    {
        Transform zone = null;
        switch (card.cardType)
        {
            case CardType.Yandere: zone = owner.yandereZoneTransform; break;
            case CardType.Menhera: zone = owner.menheraZoneTransform; break;
            case CardType.Yukimaru: zone = owner.yukimaruZoneTransform; break;
        }

        if (zone != null)
        {
            GameObject go = Instantiate(cardPrefab, zone);
            go.GetComponent<CardUI>().SetCard(card, ownerIsLocal, backSideImage, false);
        }
        UpdateOpponentHandUI();
    }

    private void ResolveAttack(Card attacker, Card target, List<Card> targetZone)
    {
        // 裏→表反映
        if (target.isFaceDown)
        {
            target.isFaceDown = false;
            Transform tZone = targetZoneTransform(targetZone);
            if (tZone != null)
            {
                foreach (Transform child in tZone)
                {
                    CardUI ui = child.GetComponent<CardUI>();
                    if (ui != null && ui.cardData != null && ui.cardData.cardName == target.cardName)
                    {
                        ui.FlipToFace();
                        break;
                    }
                }
            }

            PhotonView pv = FindObjectOfType<NetworkManager>().GetComponent<PhotonView>();
            pv.RPC("FlipCardRPC", RpcTarget.Others, target.cardName);
        }

        // 攻撃判定
        if (attacker.attack > target.defense)
        {
            MoveToDiscard(target, targetZone);
        }
        else if (attacker.attack < target.defense)
        {
            MoveToDiscard(attacker, attacker.cardType == CardType.Yandere ? player.yandereZone : player.menheraZone);
        }
        else
        {
            MoveToDiscard(attacker, attacker.cardType == CardType.Yandere ? player.yandereZone : player.menheraZone);
            MoveToDiscard(target, targetZone);
        }
    }

    private Transform targetZoneTransform(List<Card> zone)
    {
        if (zone == player.menheraZone) return player.menheraZoneTransform;
        if (zone == player.yukimaruZone) return player.yukimaruZoneTransform;
        if (zone == player.yandereZone) return player.yandereZoneTransform;
        if (zone == opponent.menheraZone) return opponent.menheraZoneTransform;
        if (zone == opponent.yukimaruZone) return opponent.yukimaruZoneTransform;
        if (zone == opponent.yandereZone) return opponent.yandereZoneTransform;
        return null;
    }

    // 墓地移動（2引数版）
    public void MoveToDiscard(Card card, List<Card> zone)
    {
        zone.Remove(card);
        UpdateOpponentHandUI();

        if (player.yandereZone.Contains(card) || player.menheraZone.Contains(card) || player.yukimaruZone.Contains(card))
            player.discardZone.Add(card);
        else
            opponent.discardZone.Add(card);

        GameObject go = Instantiate(cardPrefab, discardZone);
        go.GetComponent<CardUI>().SetCard(card, true, backSideImage, false);
        go.transform.localPosition += discardOffset * discardCount;
        discardCount++;

        // 相手に同期
        PhotonView pv = FindObjectOfType<NetworkManager>().GetComponent<PhotonView>();
        pv.RPC("MoveCardToDiscardRPC", RpcTarget.Others, card.cardName);

        CheckWin();
    }

    // 墓地移動（3引数版：BattleManager から呼ばれる用）
    public void MoveToDiscard(Card card, List<Card> discardList, List<CardUI> uiList)
    {
        UpdateOpponentHandUI();
        // データ側
        discardList.Add(card);

        // UI側
        CardUI ui = uiList.Find(cui => cui.cardData == card);
        if (ui != null)
        {
            ui.gameObject.SetActive(false);
        }

        // ネットワーク同期（相手に通知）
        NetworkManager net = FindObjectOfType<NetworkManager>();
        if (net != null)
        {
            net.SendMoveToDiscard(card);
        }

        // 勝敗判定
        CheckWin();
    }

    [PunRPC]
    public void MoveCardToDiscardRPC(string cardName)
    {
        UpdateOpponentHandUI();
        Card card = deckManager.fullDeck.Find(c => c.cardName == cardName);
        if (card == null) return;

        if (player.yandereZone.Contains(card) || player.menheraZone.Contains(card) || player.yukimaruZone.Contains(card))
            player.discardZone.Add(card);
        else
            opponent.discardZone.Add(card);

        GameObject go = Instantiate(cardPrefab, discardZone);
        go.GetComponent<CardUI>().SetCard(card, true, backSideImage, false);
        go.transform.localPosition += discardOffset * discardCount;
        discardCount++;
    }

    public void SelectAttacker(CardUI attackerUI)
    {
        if (selectedAttackerUI != null && selectedAttackerUI != attackerUI)
        {
            selectedAttackerUI.isSelected = false;
            selectedAttackerUI.selectionFrame.enabled = false;
        }

        selectedAttackerUI = attackerUI.isSelected ? attackerUI : null;
    }

    public void AttackSelectedCard(CardUI attackerUI, CardUI targetUI)
    {
        if (attackerUI == null || targetUI == null) return;

        List<CardUI> enemyUIList = targetUI.transform.parent.GetComponentsInChildren<CardUI>().ToList();
        List<Card> enemyField = enemyUIList.Select(cui => cui.cardData).ToList();
        List<Card> enemyDiscard = opponent.GetDiscardZoneList();

        BattleManager.Instance.Attack(attackerUI.cardData, enemyField, enemyUIList, enemyDiscard);

        attackerUI.isSelected = false;
        if (attackerUI.selectionFrame != null) attackerUI.selectionFrame.enabled = false;
        selectedAttackerUI = null;
    }

    public bool TryPlaceCard(CardUI cardUI)
    {
        if (cardUI == null || cardUI.cardData == null) return false;

        Card card = cardUI.cardData;
        Zone targetZone = null;

        switch (card.cardType)
        {
            case CardType.Yandere:
                targetZone = player.yandereZoneSlots.Find(z => z.transform.childCount == 0);
                break;
            case CardType.Menhera:
                targetZone = player.menheraZoneSlots.Find(z => z.transform.childCount == 0);
                break;
            case CardType.Yukimaru:
                targetZone = player.yukimaruZoneSlots.Find(z => z.transform.childCount == 0);
                break;
        }

        if (targetZone == null)
        {
            Debug.Log("置ける場所がありません");
            return false;
        }

        targetZone.AddCard(cardUI.gameObject);
        cardUI.isSelected = false;

        NetworkManager net = FindObjectOfType<NetworkManager>();
        if (net != null)
        {
            net.PlaceCardRPC(card.cardName, (int)card.cardType, card.isFaceDown);
        }

        return true;
    }

    public void CheckWin()
    {
        // ゆきまるゾーン残枚数
        int playerYukimaru = player.yukimaruZone.Count;
        int opponentYukimaru = opponent.yukimaruZone.Count;

        if (playerYukimaru > opponentYukimaru) { ShowResult("あなたの勝利！"); return; }
        else if (playerYukimaru < opponentYukimaru) { ShowResult("あなたの敗北..."); return; }

        int playerMenheraCount = player.menheraZone.Count;
        int opponentMenheraCount = opponent.menheraZone.Count;

        if (playerMenheraCount > opponentMenheraCount) { ShowResult("あなたの勝利！"); return; }
        else if (playerMenheraCount < opponentMenheraCount) { ShowResult("あなたの敗北..."); return; }

        int playerMenheraDefenseSum = player.menheraZone.Sum(c => c.defense);
        int opponentMenheraDefenseSum = opponent.menheraZone.Sum(c => c.defense);

        if (playerMenheraDefenseSum > opponentMenheraDefenseSum) { ShowResult("あなたの勝利！"); return; }
        else if (playerMenheraDefenseSum < opponentMenheraDefenseSum) { ShowResult("あなたの敗北..."); return; }

        ShowResult("引き分け");
    }

    private void ShowResult(string message)
    {
        if (resultText != null) resultText.text = message;
        Debug.Log("ゲーム結果: " + message);
        // ゲーム終了時の処理はここに追加
    }
    /// <summary>
    /// 相手の手札を裏面カードとして表示
    /// </summary>
    public void UpdateOpponentHandUI()
    {
        foreach (Transform child in opponentHandTransform)
            Destroy(child.gameObject);

        for (int i = 0; i < opponent.hand.Count; i++)
        {
            GameObject go = Instantiate(cardPrefab, opponentHandTransform);
            CardUI ui = go.GetComponent<CardUI>();
            ui.SetCard(null, false, backSideImage, true);
            go.transform.localPosition = new Vector3(i * opponentCardOffsetX, 0, 0);
        }
    }

    // MoveToDiscard や PlaceCardRPC の最後に必ず呼ぶ
    public void OnOpponentCardPlayed()
    {
        UpdateOpponentHandUI();
    }

// 自分の手札UIを更新（表面カードで横ずらし）
public void UpdatePlayerHandUI()
    {
        foreach (Transform child in playerHandTransform)
            Destroy(child.gameObject);

        for (int i = 0; i < player.hand.Count; i++)
        {
            GameObject go = Instantiate(cardPrefab, playerHandTransform);
            CardUI ui = go.GetComponent<CardUI>();
            ui.SetCard(player.hand[i], true, backSideImage, false); // 表面表示
            go.transform.localPosition = new Vector3(i * playerCardOffsetX, 0, 0);
        }
    }
    // 手札から墓地に送る処理
    public void MoveToDiscardFromHand(Card card, PlayerManager owner, PlayerManager opponent)
    {
        // 手札から削除
        owner.hand.Remove(card);

        // 墓地に追加
        owner.discardZone.Add(card);

        // UI更新
        GameObject go = Instantiate(cardPrefab, discardZone);
        go.GetComponent<CardUI>().SetCard(card, true, backSideImage, false);

        // 特殊スキルチェック
        CheckCardSkillOnDiscardFromHand(card, owner, opponent);
    }

    private void CheckCardSkillOnDiscardFromHand(Card card, PlayerManager owner, PlayerManager opponent)
    {
        if (card.cardName == "004みほみアジサイ")
        {
            // Coinオブジェクトを探す
            Coin coin = FindObjectOfType<Coin>();
            if (coin == null)
            {
                Debug.LogWarning("Coin オブジェクトが見つかりません");
                return;
            }

            bool coinIsHeads = coin.FlipCoin(); // コインを投げる

            if (!coinIsHeads)
            {
                Debug.Log("コイン裏。スキルは発動しません");
                return;
            }

            // コイン表なら相手のゆきまるを1枚墓地へ
            Card target = opponent.yukimaruZone.FirstOrDefault(c => !c.isFaceDown);
            if (target != null)
            {
                opponent.yukimaruZone.Remove(target);
                opponent.discardZone.Add(target);

                // UI更新
                GameObject go = Instantiate(cardPrefab, discardZone);
                go.GetComponent<CardUI>().SetCard(target, false, backSideImage, false);

                Debug.Log($"みほみアジサイのスキル発動！相手のゆきまる {target.cardName} を墓地に送りました");
            }
        }
    }

    // カードがクリックされたとき呼ばれる
    public void OnCardClicked(Card clickedCard)
    {
        // かんたろースキル発動中なら対象を処理
        if (waitingForTargetFromKantaro != null)
        {
            // 「みっくすおれ」だけ対象にできる
            if (clickedCard.status == "みっくすおれ")
            {
                waitingForTargetFromKantaro.ActivateKantaroSkill(clickedCard);
                waitingForTargetFromKantaro = null; // 選択終了
            }
            else
            {
                Debug.Log("対象はみっくすおれだけ");
            }
            return;

        }

        // いたろースキル発動中なら対象を処理
        if (waitingForTargetFromItaro != null)
        {
            if (clickedCard.status == "メンヘラフレシア")
            {
                waitingForTargetFromItaro.ActivateItaroSkill(clickedCard);
                waitingForTargetFromItaro = null; // スキル終了
            }
            else
            {
                Debug.Log("対象はメンヘラフレシアだけ");
            }
            return;
        }

        // 016かんたろーをクリックしたとき
        PlayerManager owner = players[currentPlayer];
        if (clickedCard.CanActivateKantaro(owner))
        {
            Debug.Log("条件を満たしています。対象のみっくすおれをクリックしてください。");
            waitingForTargetFromKantaro = clickedCard; // スキル発動モードに入る
        }

        // 017いたろーをクリックしたとき
        PlayerManager owner1 = players[currentPlayer]; // 今のプレイヤーを取得
        if (clickedCard.CanActivateItaro(owner1))
        {
            Debug.Log("条件を満たしています。対象のメンヘラフレシアをクリックしてください。");
            waitingForTargetFromItaro = clickedCard; // スキル発動モードに入る
        }

    }
}
