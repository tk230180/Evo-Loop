using System.Collections.Generic;
using UnityEngine;
using System.Linq; // リストの比較を簡単にするために使用

public class RecipeManager : MonoBehaviour
{
    public static RecipeManager instance;

    // Inspectorから設定する、ゲーム内に存在する全てのレシピのリスト
    public List<Recipe> allRecipes;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    // 選択された素材リストに一致するレシピを探す
    public CardBase FindRecipeResult(List<CardBase> selectedIngredients)
    {
        // 存在する全てのレシピをチェック
        foreach (Recipe recipe in allRecipes)
        {
            // 素材の数が一致するかどうかをまず確認
            if (recipe.ingredients.Count != selectedIngredients.Count)
            {
                continue; //数が違うなら次のレシピへ
            }

            // LINQを使って、2つのリストの中身が（順不同で）完全に一致するかチェック
            bool isMatch = recipe.ingredients.All(selectedIngredients.Contains) && selectedIngredients.All(recipe.ingredients.Contains);

            if (isMatch)
            {
                // 一致するレシピが見つかったら、その結果を返す
                return recipe.result;
            }
        }

        // 一致するレシピが何も見つからなかったら、null（無し）を返す
        return null;
    }
}