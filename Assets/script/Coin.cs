using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public bool FlipCoin()
    {
        return Random.value > 0.5f;
    }
}