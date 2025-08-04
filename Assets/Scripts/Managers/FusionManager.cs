using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using UnityEngine.SceneManagement;

public class FusionManager : MonoBehaviour
{
    public static FusionManager instance;
    public List<CardView> selectedCards = new List<CardView>();

    [Header("UI設定")]
    public GameObject fuseButton;
    public DeckDisplay deckDisplay;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (fuseButton != null)
        {
            fuseButton.SetActive(false);
        }
    }

    public void SelectCard(CardView cardView)
    {
        if (selectedCards.Contains(cardView))
        {
            selectedCards.Remove(cardView);
            cardView.SetHighlight(false);
        }
        else
        {
            if (selectedCards.Count < 2)
            {
                selectedCards.Add(cardView);
                cardView.SetHighlight(true);
            }
        }

        if (fuseButton != null)
        {
            fuseButton.SetActive(selectedCards.Count == 2);
        }
    }

    public void FuseSelectedCards()
    {
        if (selectedCards.Count != 2)
        {
            Debug.LogError("選択されているカードが2枚ではありません。");
            return;
        }

        List<CardBase> ingredients = selectedCards.Select(cardView => cardView.CardData.template).ToList();
        CardBase resultCard = RecipeManager.instance.FindRecipeResult(ingredients);

        if (resultCard != null)
        {
            // --- レシピが見つかった場合の処理 ---
            Debug.Log("レシピを発見！ " + resultCard.cardName + " を生成します。");

            // 1. マスターデッキから素材カードを削除
            foreach (CardBase ingredient in ingredients)
            {
                PlayerDeck.instance.masterDeck.Remove(ingredient);
            }

            // 2. マスターデッキに結果カードを追加
            PlayerDeck.instance.masterDeck.Add(resultCard);
        }
        else
        {
            // --- レシピが見つからなかった場合の処理（汎用合成） ---
            Debug.Log("レシピにない組み合わせです。汎用合成を行います。");

            CardBase base1 = ingredients[0];
            CardBase base2 = ingredients[1];

            // 1. 優先するカードを決定
            CardBase heirCard;
            if (base1.cardRarity > base2.cardRarity) heirCard = base1;
            else if (base2.cardRarity > base1.cardRarity) heirCard = base2;
            else heirCard = selectedCards[0].CardData.template;

            // 2. 新しいカードのベースデータを動的に生成
            CardBase newGenericCard = ScriptableObject.Instantiate(heirCard);

            // 3. 新しいカードの性能を計算
            newGenericCard.name = heirCard.cardName + " (合成)";
            newGenericCard.cardName = heirCard.cardName;
            newGenericCard.description = heirCard.description;
            newGenericCard.cardRarity = heirCard.cardRarity;
            newGenericCard.cardType = heirCard.cardType;
            newGenericCard.cardElement = heirCard.cardElement;
            newGenericCard.basePower = base1.basePower + base2.basePower;
            newGenericCard.blockAmount = base1.blockAmount + base2.blockAmount;
            newGenericCard.cost = Mathf.Max(base1.cost, base2.cost);

            // 4. マスターデッキから素材カードを削除
            foreach (CardBase ingredient in ingredients)
            {
                PlayerDeck.instance.masterDeck.Remove(ingredient);
            }

            // 5. マスターデッキに新しい汎用カードを追加
            PlayerDeck.instance.masterDeck.Add(newGenericCard);
            Debug.Log("汎用合成カード " + newGenericCard.cardName + " をデッキに追加しました。");
        }

        // 選択状態をリセットし、UIを更新
        foreach (CardView cardView in selectedCards)
        {
            cardView.SetHighlight(false);
        }
        selectedCards.Clear();
        fuseButton.SetActive(false);
        deckDisplay.RefreshDisplay();

        SceneManager.LoadScene("BattleScene");
    }
}