using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CardView))]
public class CardBattleBehavior : MonoBehaviour, IPointerClickHandler
{
    private CardView cardView;

    void Awake()
    {
        cardView = GetComponent<CardView>();
    }

    // カードがクリックされたときの処理を以下のように書き換える
    public void OnPointerClick(PointerEventData eventData)
    {
        // プレイヤーのターンでなければ、何もしない
        if (TurnManager.instance.currentState != TurnState.PlayerTurn)
        {
            return;
        }

        // カードのコストを取得
        int cost = cardView.CardData.template.cost;

        // PlayerManagerが存在し、かつエナジーが足りているかチェック
        if (PlayerManager.instance != null && PlayerManager.instance.CanPlayCard(cost))
        {
            // 1. エナジーを消費する
            PlayerManager.instance.SpendEnergy(cost);

            // 2. 敵にダメージを与える
            // 攻撃力があれば、敵にダメージ
            if (cardView.CardData.template.basePower > 0)
            {
                Enemy.instance.TakeDamage(cardView.CardData.template.basePower);
            }
            // ブロック値があれば、プレイヤーにブロックを追加
            if (cardView.CardData.template.blockAmount > 0)
            {
                PlayerManager.instance.AddBlock(cardView.CardData.template.blockAmount);
            }

            // 3. 使用したカードを手札から削除する
            if (HandManager.instance != null)
            {
                // 使用したカードのデータを、まず捨て札リストに追加する
                DeckManager.instance.DiscardCard(cardView.CardData);

                // その後、手札からカードを削除する
                HandManager.instance.RemoveCardFromHand(cardView);
            }
        }
        else
        {
            Debug.Log("エナジーが足りません！");
        }
    }
}