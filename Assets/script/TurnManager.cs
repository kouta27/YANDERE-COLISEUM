using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Photon.Pun;

public class TurnManager : MonoBehaviourPun
{
    public static TurnManager Instance;
    public int currentPlayer = 0; // 0=自分, 1=相手

    private void Awake()
    {
        Instance = this;
    }

    public bool IsMyTurn()
    {
        return currentPlayer == 0; // 自分を0とする前提
    }

    public void EndTurn()
    {
        Debug.Log("ターンエンドが押されました");
        currentPlayer = (currentPlayer + 1) % 2;
        photonView.RPC("SyncTurn", RpcTarget.Others, currentPlayer);
    }

    [PunRPC]
    void SyncTurn(int newTurn)
    {
        currentPlayer = newTurn;
    }

}

