using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CardView))]
public class CardSynthesisBehavior : MonoBehaviour, IPointerClickHandler
{
    private CardView cardView;

    void Awake()
    {
        cardView = GetComponent<CardView>();
    }

    // カードがクリックされたときの処理
    public void OnPointerClick(PointerEventData eventData)
    {
        // 合成マネージャーが存在するか確認
        if (FusionManager.instance != null)
        {
            FusionManager.instance.SelectCard(cardView);
        }
    }
}