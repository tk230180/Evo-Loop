using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class CardInstance
{
    public CardBase template;
    public int currentPower;
    public List<string> fusionHistory;

    public CardInstance(CardBase baseCard)
    {
        template = baseCard;
        currentPower = baseCard.basePower;
        fusionHistory = new List<string> { baseCard.cardName };
    }
}
