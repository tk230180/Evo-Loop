using UnityEngine;
using UnityEngine.UI;
using TMPro;

// 敵の行動の種類を定義
public enum EnemyActionType { Attack, Defend }

public class Enemy : MonoBehaviour
{
    public static Enemy instance;

    [Header("ステータス")]
    public int maxHealth = 50;
    public int attackPower = 10;
    public int blockAmount = 5; // 防御行動で得るブロック値
    private int currentHealth;
    private int currentBlock = 0;

    [Header("UI")]
    public Slider healthBar;
    public TMP_Text healthText; // HP数字表示用のUIを追加
    public TMP_Text blockText;

    [Header("インテント")]
    public Image intentIcon; // インテント表示用のUI Image
    public TMP_Text intentText; // 数字表示用のUI Text
    public Sprite attackIntentSprite; // 攻撃予告用のスプライト
    public Sprite defendIntentSprite; // 防御予告用のスプライト

    // 次に実行する行動を保存しておく変数
    private EnemyActionType nextAction;

    // ゲーム開始前に一度だけ呼ばれる
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // ゲーム開始時に呼ばれる
    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        UpdateHealthBar();

        UpdateBlockUI(); // ブロックUIの初期化を追加
        // バトル開始時に最初の行動を決める
        DecideNextAction();
    }

    // 次の行動をランダムに決定し、インテントを表示する
    public void DecideNextAction()
    {
        // TODO: 敵のブロックUIを更新する処理

        // TODO: デバフ、バフなどの項目を追加する
        // 0か1をランダムに選ぶ
        if (Random.Range(0, 2) == 0)
        {
            // 攻撃を選択
            nextAction = EnemyActionType.Attack;
            intentIcon.sprite = attackIntentSprite;
            intentText.text = attackPower.ToString(); // 攻撃力を表示
        }
        else
        {
            // 防御を選択
            nextAction = EnemyActionType.Defend;
            intentIcon.sprite = defendIntentSprite;
            intentText.text = blockAmount.ToString(); // ブロック値を表示
        }
        // アイコンを有効にして表示
        intentIcon.gameObject.SetActive(true);
    }

    public void ResetBlock()
    {
        currentBlock = 0;
        UpdateBlockUI();
    }

    // 予告していた行動を実行する
    public void PerformAction()
    {
        intentIcon.gameObject.SetActive(false);

        switch (nextAction)
        {
            case EnemyActionType.Attack:
                Debug.Log("敵が予告通り攻撃！");
                PlayerManager.instance.TakeDamage(attackPower);
                break;
            case EnemyActionType.Defend:
                Debug.Log("敵が予告通り防御！");
                currentBlock += blockAmount;
                UpdateBlockUI(); // ブロックUIを更新
                break;
        }
    }

    // ダメージを受ける処理（ブロックを考慮）
    public void TakeDamage(int damage)
    {
        int damageToDeal = damage - currentBlock;
        if (damageToDeal < 0)
        {
            damageToDeal = 0;
        }

        currentBlock -= damage;
        if (currentBlock < 0)
        {
            currentBlock = 0;
        }

        currentHealth -= damageToDeal;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log("敵が " + damage + " ダメージを受けた！残りHP: " + currentHealth);
        UpdateHealthBar();
        UpdateHealthUI();
        UpdateBlockUI(); // ブロックUIを更新

        if (currentHealth <= 0) Die();
    }

    void UpdateHealthUI()
    {
        if (healthBar != null)
        {
            healthBar.value = (float)currentHealth / maxHealth;
        }
        if (healthText != null)
        {
            healthText.text = currentHealth + " / " + maxHealth;
        }
    }

    void UpdateBlockUI()
    {
        if (blockText != null)
        {
            blockText.text = currentBlock.ToString();
            // 親オブジェクト（EnemyBlockDisplay）の表示・非表示を切り替える
            blockText.transform.parent.gameObject.SetActive(currentBlock > 0);
        }
    }

    // HPバーの表示を更新する
    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = (float)currentHealth / maxHealth;
        }
    }

    // HPが0になったときの処理
    void Die()
    {
        Debug.Log("敵を倒した！");
        // 敵が消える
        gameObject.SetActive(false);
    }
}