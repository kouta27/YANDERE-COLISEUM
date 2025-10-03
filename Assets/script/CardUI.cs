using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Photon.Pun;

public class CardUI : MonoBehaviour
{
    public Image cardImage;
    public TMP_Text attackText;
    public TMP_Text defenseText;
    public bool isSelected = false;
    public Image selectionFrame; // Inspectorで枠用Imageを割り当て

    [HideInInspector] public Card cardData;
    private bool isOwner;            // このクライアントの“所有カード（＝自分のカード）”か
    private Sprite backSprite;       // 裏面画像（Inspectorから渡す）

    public void ToggleSelect()
    {
        isSelected = !isSelected;
        if (selectionFrame != null)
            selectionFrame.enabled = isSelected; // 枠表示
    }

    public void SetCard(Card card, bool owner = true, Sprite backSprite = null, bool isInHand = true)
    {
        cardData = card;
        isOwner = owner;
        this.backSprite = backSprite;

        if (isInHand)
        {
            if (isOwner) ShowFront();
            else ShowBack();
        }
        else
        {
            if (cardData != null && cardData.isFaceDown)
            {
                if (isOwner) ShowFront();
                else ShowBack();
            }
            else
            {
                ShowFront();
            }
        }
    }

    private void ShowFront()
    {
        if (cardData == null) return;
        cardImage.sprite = cardData.image;
        attackText.text = cardData.attack.ToString();
        defenseText.text = cardData.defense.ToString();
    }

    private void ShowBack()
    {
        if (backSprite != null) cardImage.sprite = backSprite;
        attackText.text = "";
        defenseText.text = "";
    }

    public void FlipToFace()
    {
        if (cardData == null) return;
        cardData.isFaceDown = false;
        ShowFront();
    }

    // クリック時の処理
    public void OnCardClicked()
    {
        // 相手カードの操作
        if (!isOwner)
        {
            // 攻撃対象として選択可能か？
            CardUI selectedAttacker = FindObjectOfType<GameManager>().selectedAttackerUI;
            if (selectedAttacker != null && cardData.cardType != CardType.Yandere)
            {
                GameManager.Instance.AttackSelectedCard(selectedAttacker, this);
            }
            return;
        }

        // ? 自分のカードでも、相手ターンなら操作禁止
        if (!TurnManager.Instance.IsMyTurn())
        {
            Debug.Log("自分のターンではないので操作できません");
            return;
        }

        // 攻撃用（ヤンデレカード選択）
        if (cardData.cardType == CardType.Yandere)
        {
            ToggleSelect();
            GameManager.Instance.SelectAttacker(this);
            return;
        }

        // ? ここで「手札からカードを置く処理」を呼ぶ
        if (GameManager.Instance.TryPlaceCard(this))
        {
            // カードを置けたらターン終了
            TurnManager.Instance.EndTurn();
        }
    }
}
