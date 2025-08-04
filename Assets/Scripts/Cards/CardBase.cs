using UnityEngine;

// カードの種類を定義
public enum CardType { Attack, Skill, Power, Material }
// カードの属性を定義
public enum CardElement { None, Fire, Water, Poison, Holy }
// カードのレアリティを定義（下にいくほど高レア）
public enum Rarity { Normal, Rare, Epic, Legendary, Unique }

[CreateAssetMenu(menuName = "Card/BaseCard")]
public class CardBase : ScriptableObject
{
    [Header("基本情報")]
    public string cardName;
    public Sprite artwork;
    [TextArea]
    public string description;

    [Header("カードの分類")]
    public CardType cardType;
    public CardElement cardElement;
    public Rarity cardRarity; 

    [Header("戦闘パラメータ")]
    public int cost = 1;
    public int basePower = 0;
    public int blockAmount = 0;

    [Header("特殊効果")]
    public bool exhausts = false;
}