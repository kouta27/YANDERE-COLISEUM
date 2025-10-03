using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum CardType
{
    Yandere,   // 攻撃できる
    Menhera,   // 防御専用
    Yukimaru   // 本命、攻撃されやすい
}

[System.Serializable]
public class Card
{
    public string cardName;
    public CardType cardType;
    public int attack;
    public int defense;
    public string skillName;
    public string skillEffect;
    public string status;
    public Sprite image;

    // メンヘラカードの裏表管理
    public bool isFaceDown = true;
    public bool isSideways = false; // ヨコ状態フラグ

    // 016かんたろーのスキル判定
    public bool CanActivateKantaro(PlayerManager owner)
    {
        if (cardName != "016かんたろー") return false;

        bool hasNagisa = owner.yandereZone.Exists(c => c.cardName == "なぎさ・イチゴオーレ");
        bool hasRikana = owner.yandereZone.Exists(c => c.cardName == "りかな・ミルヒオーレ");
        bool hasAyano = owner.yandereZone.Exists(c => c.cardName == "あやの・カフェオーレ");

        return hasNagisa && hasRikana && hasAyano;
    }

    // かんたろースキルの実行（対象をヨコ状態にする）
    public void ActivateKantaroSkill(Card target)
    {
        if (target.status == "みっくすおれ")
        {
            target.isSideways = true;
            Debug.Log(target.cardName + " がヨコ状態になりました（攻撃力+1）");
        }
    }

    // 017いたろーのスキル判定
    public bool CanActivateItaro(PlayerManager owner)
    {
        if (cardName != "017いたろー") return false;

        int count = 0;
        count += owner.menheraZone.Count(c => c.cardName == "メンヘラフレシア" && !c.isFaceDown);
        count += owner.yandereZone.Count(c => c.cardName == "メンヘラフレシア");
        count += owner.yukimaruZone.Count(c => c.cardName == "メンヘラフレシア");

        return count >= 3;
    }

    // スキル実行（対象をヨコ状態にする）
    public void ActivateItaroSkill(Card target)
    {
        if (target.status == "メンヘラフレシア")
        {
            target.isSideways = true;
            Debug.Log(target.cardName + " がヨコ状態になりました（攻撃力+1）");
        }
    }

}
