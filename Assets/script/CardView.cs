using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CardView : MonoBehaviour
{
    public Image cardImage;      // 表面の絵柄
    public Sprite cardBackSprite; // 裏面の画像
    private Sprite cardFrontSprite; // 元々の絵柄
    private bool isOwner; // 自分のカードか？

    public void SetCard(Sprite front, bool isMine)
    {
        cardFrontSprite = front;
        isOwner = isMine;
        UpdateView();
    }

    private void UpdateView()
    {
        if (isOwner)
        {
            // 自分のカードは表表示
            cardImage.sprite = cardFrontSprite;
        }
        else
        {
            // 相手のカードは裏面
            cardImage.sprite = cardBackSprite;
        }
    }
}

