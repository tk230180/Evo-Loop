using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using System.Linq;

public class DeckManager : MonoBehaviour
{
    public static DeckManager instance;

    public bool IsDeckReady { get; private set; } = false;

    // ゲーム中に実際に使用するカードのリスト
    private List<CardInstance> deck = new List<CardInstance>();
    // 捨て札のリストを追加
    private List<CardInstance> discardPile = new List<CardInstance>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    IEnumerator Start()
    {
        // 他の全てのスクリプトの準備が整うのを1フレーム待つ
        yield return null;

        BuildDeck();
    }

    // テンプレートから実際のデッキを構築する
    void BuildDeck()
    {
        // PlayerDeckのマスターデッキからカードインスタンスを生成する
        foreach (CardBase cardBase in PlayerDeck.instance.masterDeck)
        {
            deck.Add(new CardInstance(cardBase));
        }

        ShuffleDeck();

        IsDeckReady = true;
        Debug.Log("DeckManagerの準備完了。");
    }

    // 山札をシャッフルする
    void ShuffleDeck()
    {
        System.Random rng = new System.Random();
        deck = deck.OrderBy(a => rng.Next()).ToList();
        Debug.Log("山札をシャッフルしました。");
    }

    // カードを捨て札にする処理を追加
    public void DiscardCard(CardInstance card)
    {
        discardPile.Add(card);
    }

    // DrawCards関数を修正
    public void DrawCards(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            // 山札が空になったら、捨て札をシャッフルして山札に戻す
            if (deck.Count <= 0)
            {


                if (discardPile.Count > 0)
                {
                    deck.AddRange(discardPile); // 捨て札を全て山札に移動
                    discardPile.Clear();        // 捨て札を空にする
                    ShuffleDeck();              // 山札をシャッフル
                }
                else
                {
                    Debug.Log("山札も捨て札も空です！");
                    break; // 引けるカードがないので処理を終了
                }
            }

            // 山札の一番上のカードを取得
            CardInstance cardToDraw = deck[0];
            deck.RemoveAt(0);
            HandManager.instance.AddCardToHand(cardToDraw);
        }
    }
}