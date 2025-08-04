using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    // このマネージャーにどこからでもアクセスできるようにするためのインスタンス
    public static HandManager instance;

    [Header("手札管理")]
    public List<CardInstance> cardsInHand = new List<CardInstance>(); // データ上の手札リスト

    [Header("設定項目")]
    public GameObject cardViewPrefab; // カードUIのプレハブ
    public Transform handPanel;       // カードUIを並べるパネル

    // ゲーム開始時に一度だけ呼ばれる
    private void Awake()
    {
        // もしインスタンスがまだなければ自分を登録し、すでに存在すれば自分を破棄する
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 新しいカードを手札に追加する処理
    public void AddCardToHand(CardInstance newCard)
    {
        // データリストにカードを追加
        cardsInHand.Add(newCard);

        // UIを生成して手札パネルの子にする
        GameObject cardGO = Instantiate(cardViewPrefab, handPanel);
        CardView cardView = cardGO.GetComponent<CardView>();
        cardView.SetCard(newCard); // 生成したUIにカード情報を設定
    }

    // 手札から指定されたカードを削除する処理
    public void RemoveCardFromHand(CardView cardView)
    {
        if (cardView != null && cardsInHand.Contains(cardView.CardData))
        {
            // データリストからカードを削除
            cardsInHand.Remove(cardView.CardData);
            // UIのゲームオブジェクトをシーンから削除
            Destroy(cardView.gameObject);
        }
    }

    // 手札をすべてクリアする（テスト用などに使用）
    public void ClearHand()
    {
        foreach (Transform child in handPanel)
        {
            Destroy(child.gameObject);
        }
        cardsInHand.Clear();
    }
    public void DiscardHand()
    {
        // 手札にあるカードの数だけ繰り返す
        for (int i = handPanel.childCount - 1; i >= 0; i--)
        {
            CardView cardView = handPanel.GetChild(i).GetComponent<CardView>();
            if (cardView != null)
            {

                // データを捨て札リストに移動
                DeckManager.instance.DiscardCard(cardView.CardData);
                // UIをシーンから削除
                Destroy(cardView.gameObject);
            }
        }
        // データリストをクリア
        cardsInHand.Clear();
    }
}