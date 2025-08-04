using System.Collections.Generic;
using UnityEngine;

public class PlayerDeck : MonoBehaviour
{
    public static PlayerDeck instance;

    // ゲーム全体で共有するマスターデッキのリスト
    public List<CardBase> masterDeck = new List<CardBase>();

    private void Awake()
    {
        // シングルトンと、シーンを移動してもこのオブジェクトが破壊されないようにする設定
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}