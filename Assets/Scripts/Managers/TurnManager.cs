using UnityEngine;
using System.Collections;

public enum TurnState { PlayerTurn, EnemyTurn }

public class TurnManager : MonoBehaviour
{
    public static TurnManager instance;

    public TurnState currentState;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    IEnumerator Start()
    {
        // DeckManagerの準備ができるまで待つ
        while (DeckManager.instance == null || !DeckManager.instance.IsDeckReady)
        {
            yield return null;
        }

        // 準備ができたらプレイヤーのターンを開始
        StartPlayerTurn();
    }

    // プレイヤーのターンを開始する処理
    public void StartPlayerTurn()
    {
        currentState = TurnState.PlayerTurn;
        Debug.Log("プレイヤーのターンです。");

        // PlayerManagerが存在すれば、ターン開始処理（エナジー回復など）を呼び出す
        if (PlayerManager.instance != null)
        {
            PlayerManager.instance.StartTurn();
        }

        // ターン開始時にカードを5枚引く
        DeckManager.instance.DrawCards(5);
    }

    // プレイヤーのターンを終了する処理
    public void EndPlayerTurn()
    {
        currentState = TurnState.EnemyTurn;
        // 敵のターン処理をコルーチンで実行

        HandManager.instance.DiscardHand(); // 手札を全て捨てる

        StartCoroutine(EnemyTurnRoutine());
    }

    // 敵のターンの一連の流れ
    IEnumerator EnemyTurnRoutine()
    {
        Debug.Log("敵のターンになりました。");

        // 敵のターン開始時に、まず前のターンのブロックをリセットする
        if (Enemy.instance != null)
        {
            Enemy.instance.ResetBlock();
        }

        yield return new WaitForSeconds(1f);

        // 敵が予告していた行動を実行
        if (Enemy.instance != null)
        {
            Enemy.instance.PerformAction();
        }

        yield return new WaitForSeconds(1f);

        // 敵が次のターンの行動を決定し、インテントを更新
        if (Enemy.instance != null)
        {
            Enemy.instance.DecideNextAction();
        }

        StartPlayerTurn();
    }
}