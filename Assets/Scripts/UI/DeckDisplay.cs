using UnityEngine;

public class DeckDisplay : MonoBehaviour
{
    [Header("設定項目")]
    public GameObject cardViewPrefab;
    public Transform displayPanel;

    void Start()
    {
        // Start時に一度、表示を更新する
        RefreshDisplay();
    }

    // カードの表示を更新する関数
    public void RefreshDisplay()
    {
        if (PlayerDeck.instance == null)
        {
            Debug.LogError("PlayerDeckが見つかりません！");
            return;
        }

        // 既存のカード表示を一度全て削除
        foreach (Transform child in displayPanel)
        {
            Destroy(child.gameObject);
        }

        // 現在のマスターデッキの全カードをループ処理して表示
        foreach (CardBase cardBase in PlayerDeck.instance.masterDeck)
        {
            var instance = new CardInstance(cardBase);
            GameObject cardGO = Instantiate(cardViewPrefab, displayPanel);
            CardView cardView = cardGO.GetComponent<CardView>();
            cardView.SetCard(instance);
        }
    }
}