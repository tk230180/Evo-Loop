using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    public static PlayerManager instance;

    [Header("ステータス")]
    public int maxHealth = 80;
    private int currentHealth;
    private int currentBlock = 0; 

    [Header("エナジー")]
    public int maxEnergy = 3;
    private int currentEnergy;

    [Header("UI")]
    public TMP_Text energyText;
    public Slider healthBar;
    public TMP_Text healthText; 
    public TMP_Text blockText;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        currentHealth = maxHealth;
        UpdateHealthBar();
        UpdateHealthUI(); // 名前を変更
        UpdateBlockUI(); // ブロックUIの初期化を追加

        StartTurn();
    }

    // TakeDamage関数を修正して、ブロックを考慮させる
    public void TakeDamage(int damage)
    {
        int damageToDeal = damage - currentBlock;
        if (damageToDeal < 0) damageToDeal = 0;

        currentBlock -= damage;
        if (currentBlock < 0) currentBlock = 0;

        currentHealth -= damageToDeal;
        if (currentHealth < 0) currentHealth = 0;

        Debug.Log("プレイヤーが " + damage + " ダメージを受けた！" + (damage - damageToDeal) + " はブロックされた。");
        UpdateHealthBar();
        UpdateHealthUI(); 
        UpdateBlockUI();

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

    // ブロックを追加する関数を追加
    public void AddBlock(int amount)
    {
        currentBlock += amount;
        UpdateBlockUI();
    }

    // ブロックUIを更新する関数を追加
    void UpdateBlockUI()
    {
        if (blockText != null)
        {
            blockText.text = currentBlock.ToString();
            // ブロックが0より大きい時だけ表示する
            blockText.transform.parent.gameObject.SetActive(currentBlock > 0);
        }
    }

    // StartTurn関数を修正して、ターン開始時にブロックを0に戻す
    public void StartTurn()
    {
        currentBlock = 0; // ブロックをリセット
        UpdateBlockUI();  // UIを更新

        currentEnergy = maxEnergy;
        UpdateEnergyUI();
    }

    // HPバーの表示を更新する処理を追加
    void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = (float)currentHealth / maxHealth;
        }
    }

    void Die()
    {
        Debug.Log("ゲームオーバー...");
        // TODO: ゲームオーバー処理
    }

    // カードをプレイしようとする処理
    public bool CanPlayCard(int cost)
    {
        // 現在のエナジーがコスト以上か？
        return currentEnergy >= cost;
    }

    // エナジーを消費する処理
    public void SpendEnergy(int cost)
    {
        currentEnergy -= cost;
        UpdateEnergyUI();
    }

    // エナジーUIを更新する
    void UpdateEnergyUI()
    {
        if (energyText != null)
        {
            energyText.text = currentEnergy + " / " + maxEnergy;
        }
    }
}