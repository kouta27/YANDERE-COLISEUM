using UnityEngine;
using System.Linq;  // LINQを使うために必要

[CreateAssetMenu(fileName = "NewCard", menuName = "Card Game/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    public CardType cardType;
    public int attack;
    public int defense;
    public string skillEffect;
    public string status;
    public Sprite image;

    public bool isFaceDown; // メンヘラカードの裏表管理

    public int GetDefense(PlayerManager player, PlayerManager opponent, Card attackingCard = null)
    {
        // 基本守備力
        int value = defense;
        if (isFaceDown) return value;//裏表示ならスキルは使わない

        //006もえこアイビーの特殊効果
        if (cardName == "006もえこアイビー")
        {
            bool hasClara = player.yandereZone.Exists(c => c.cardName == "007萌森クララ");
            if (hasClara) value = 3;
        }

        // 「002まつりマツリカ」の特殊効果
        if (cardName == "002まつりマツリカ")
        {
            // メンヘラカードでオモテ表示のものだけをカウント
            int count = player.menheraZone
                .Where(c => c.status == "メンヘラフレシア" && c.cardName != this.cardName && !c.isFaceDown)
                .Count();

            if (count >= 3)
            {
                value = 3;
            }
        }

        // 008ねねねアネモネのスキル
        if (cardName == "008ねねねアネモネ" && !isFaceDown)
        {
            // 相手の攻撃力が1のカードがいるか確認
            bool hasWeakOpponent = opponent.yandereZone.Concat(opponent.menheraZone)
            .Concat(opponent.yukimaruZone)
                                        .Any(c => c.attack == 1);
            if (hasWeakOpponent)
            {
                value = 1;
            }
        }
        // 013さなえ・ココアオーレのスキル
        if (cardName == "013さなえ・ココアオーレ" && !isFaceDown && attackingCard != null)
        {
            if (attackingCard.status == "みっくすおれ")
            {
                value = 0;
            }
        }

        return value;
    }
    public int GetAttack(PlayerManager player)
    {
        int value = attack;

        if (isFaceDown) return value; // 裏ならスキルなし

        if (cardName == "003メギ")
        {
            // フィールド上のカードを確認
            int bonus = 0;

            foreach (var c in player.yandereZone.Concat(player.menheraZone).Concat(player.yukimaruZone))
            {
                if (!c.isFaceDown && (c.cardName == "ミクリ" || c.cardName == "ツナ" || c.cardName == "エンゼリカ" || c.cardName == "ホタロー"))
                {
                    bonus += 1;
                }
            }

            value += bonus;
        }
        // 005あゆめスイセンのスキル
        if (cardName == "005あゆめスイセン")
        {
            // 自分の墓地に「ゆきまる」がいない場合
            bool hasYukimaru = player.discardZone.Any(c => c.cardType == CardType.Yukimaru);
            if (!hasYukimaru)
            {
                value = 1;
            }
        }
        // 007萌森クララのスキル
        if (cardName == "007萌森クララ")
        {
            // メンヘラゾーンにオモテ表示の「006もえこアイビー」がいるか
            Card moeCard = player.menheraZone.FirstOrDefault(c => c.cardName == "006もえこアイビー" && !c.isFaceDown);
            if (moeCard != null)
            {
                value = 4;

                // 「006もえこアイビー」をお墓に送る
                player.menheraZone.Remove(moeCard);
                player.discardZone.Add(moeCard);

                // UI反映やネット同期はGameManager経由で行う場合
                GameManager.Instance.MoveToDiscard(moeCard, player.menheraZone);
            }
        }
        // 011りかな・ミルヒオーレのスキル
        if (cardName == "011りかな・ミルヒオーレ" && !isFaceDown)
        {
            Coin coin = Object.FindObjectOfType<Coin>();
            bool isHeads = coin.FlipCoin(); // コインを投げる（true=オモテ, false=ウラ）
            if (!isHeads)
            {
                value = 1;
            }
        }

        return value;
    }

    // 手札から墓地に送るときのスキル
    public void OnSentFromHandToDiscard(PlayerManager self, PlayerManager opponent)
    {
        if (cardName != "004みほみアジサイ") return;
        Coin coin = Object.FindObjectOfType<Coin>();
        bool coinIsHeads = coin.FlipCoin();

        if (!coinIsHeads) return;

        // 相手のゆきまるカードを1枚選んで墓地へ
        Card target = opponent.yukimaruZone.FirstOrDefault(c => !c.isFaceDown);
        if (target != null)
        {
            opponent.yukimaruZone.Remove(target);
            opponent.discardZone.Add(target);

            // UIも更新
            GameObject go = Instantiate(GameManager.Instance.cardPrefab, GameManager.Instance.discardZone);
            go.GetComponent<CardUI>().SetCard(target, false, GameManager.Instance.backSideImage, false);
        }
    }
}
