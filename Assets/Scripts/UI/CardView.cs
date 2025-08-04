using UnityEngine;
using UnityEngine.UI;
using TMPro;

// IPointerClickHandler‚Æusing EventSystems‚ğíœ
public class CardView : MonoBehaviour
{
    // E_CardMode‚Ìenum‚ÆcurrentMode•Ï”‚ğíœ

    [Header("UI References")]
    public Image artworkImage;
    public TMP_Text nameText;
    public TMP_Text powerText;
    public TMP_Text descriptionText;
    public Image highlightImage;
    public TMP_Text costText;

    public CardInstance CardData { get; private set; }

    public void SetCard(CardInstance cardInstance)
    {
        CardData = cardInstance;

        nameText.text = CardData.template.cardName;
        powerText.text = CardData.currentPower.ToString();
        descriptionText.text = CardData.template.description;
        artworkImage.sprite = CardData.template.artwork;
        costText.text = CardData.template.cost.ToString();
    }

    // OnPointerClickŠÖ”‚ğíœ

    public void SetHighlight(bool on)
    {
        highlightImage.color = on ? Color.yellow : Color.white;
    }
}