using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance;
    Card attackingCard;

    private void Awake()
    {
        Instance = this;

    }

    /// <summary>
    /// 攻撃処理
    /// </summary>
    /// <param name="attacker">攻撃カード（ヤンデレ限定）</param>
    /// <param name="enemyField">相手のフィールドカードデータリスト</param>
    /// <param name="enemyUIList">相手のCardUIリスト（表裏を反映するため）</param>
    /// <param name="enemyDiscard">相手の墓地リスト</param>
    public void Attack(Card attacker, List<Card> enemyField, List<CardUI> enemyUIList, List<Card> enemyDiscard)
    {

        if (attacker.cardType != CardType.Yandere)
        {
            Debug.Log("ヤンデレカード以外は攻撃できません");
            return;
        }

        // ① メンヘラを探す
        Card target = enemyField.Find(c => c.cardType == CardType.Menhera);

        // ② メンヘラがいなければゆきまるを探す
        if (target == null)
        {
            target = enemyField.Find(c => c.cardType == CardType.Yukimaru);
        }

        if (target == null)
        {
            Debug.Log("攻撃対象がいません");
            return;
        }

        // ③ 裏ならめくる
        if (target.isFaceDown)
        {
            target.isFaceDown = false;

            // UIも更新
            CardUI ui = enemyUIList.Find(cui => cui.cardData == target);
            if (ui != null) ui.FlipToFace();

            // Photonで相手に裏→表にめくったことを通知
            NetworkManager net = FindObjectOfType<NetworkManager>();
            if (net != null)
            {
                net.SendFlipCard(target); // 自分の操作で相手にも反映
            }
        }

        // ④ 攻撃判定
        if (attacker.attack > target.defense)
        {
            Debug.Log($"{attacker.cardType} が {target.cardType} を破壊！");

            enemyField.Remove(target);

            // ✅ GameManager経由で墓地送り（UI & RPC 同期込み）
            GameManager.Instance.MoveToDiscard(target, enemyDiscard, enemyUIList);
        }

        // 攻撃後、ヨコ状態の「みっくすおれ」を元に戻す
        if (attackingCard.status == "みっくすおれ" && attackingCard.isSideways)
        {
            attackingCard.isSideways = false;
        }

        if (attackingCard.status == "メンヘラフレシア" && attackingCard.isSideways)
        {
            attackingCard.isSideways = false;
        }


    }
}
