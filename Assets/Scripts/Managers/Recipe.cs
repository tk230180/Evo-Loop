using System.Collections.Generic;
using UnityEngine;

// Createアセットメニューからレシピを作成できるようにする
[CreateAssetMenu(fileName = "New Recipe", menuName = "Recipe")]
public class Recipe : ScriptableObject
{
    [Header("合成に必要な素材カード")]
    public List<CardBase> ingredients;

    [Header("合成結果として生まれるカード")]
    public CardBase result;
}