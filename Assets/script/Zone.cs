using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zone : MonoBehaviour
{
    public string zoneName; // "Yandere" "Menhera" "Yukimaru"
    public Transform[] slots; // 6個のスロットをインスペクターにアサイン

    private int currentIndex = 0; // 今どのスロットに置くか

    // カードがこのゾーンに置かれたときに呼ぶ関数
    public void AddCard(GameObject cardObj)
    {
        if (currentIndex >= slots.Length)
        {
            Debug.Log(zoneName + "ゾーンがいっぱいです！");
            return;
        }

        // 指定スロットにカードを置く
        cardObj.transform.SetParent(slots[currentIndex], false);
        currentIndex++;
    }
}

