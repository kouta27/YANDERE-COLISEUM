using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardClickHandler : MonoBehaviour, IPointerClickHandler
{
    public Card thisCard; // この見た目に対応するカードデータ
    private Card card;

    void Start()
    {
        card = GetComponent<Card>();
    }

    void OnMouseDown()
    {
        // クリックされたカードをGameManagerに渡す
        GameManager.Instance.OnCardClicked(card);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // クリックされたら GameManager に通知する
        GameManager.Instance.OnCardClicked(thisCard);
    }
}