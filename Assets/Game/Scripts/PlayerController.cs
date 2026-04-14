using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("移動設定")]
    [SerializeField] private float forwardSpeed = 8.0f;
    [SerializeField] private float turnSpeed = 150.0f;
    [SerializeField] private float dashMultiplier = 2.0f; // 20fは速すぎるので調整

    [Header("リスポーン設定")]
    [SerializeField] private GameObject visuals;
    [SerializeField] private float respawnTime = 1.0f;
    [SerializeField] private float invincibilityTime = 2.0f;

    [Header("スタミナ設定")]
    [SerializeField] private Slider staminaSlider;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float dashCost = 30f;
    [SerializeField] private float regenRate = 15f;
    [SerializeField] private float dashThreshold = 20f; // ダッシュ開始に必要な最低スタミナ
    [SerializeField] private Color normalColor = Color.yellow;
    [SerializeField] private Color lowColor = Color.red;

    private CharacterController characterController;
    private bool isInvincible = false;
    private bool isDead = false;
    private float currentStamina;
    private bool isStaminaLow = false; // 新規ダッシュ不可状態か
    private bool isGameActive = true;

    // 操作用入力フラグ
    private float mobileTurnInput = 0f;
    private bool isDashing = false;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        currentStamina = maxStamina;

        if (staminaSlider != null)
        {
            staminaSlider.maxValue = maxStamina;
            staminaSlider.value = maxStamina;
        }
    }

    // --- UIボタンからの入力受け取り ---
    public void SetTurnInput(float value) => mobileTurnInput = value;

    public void SetDashInput(bool active)
    {
        // ボタンが「押された瞬間」に、スタミナが足りているかチェック
        if (active && !isDashing)
        {
            if (currentStamina < dashThreshold)
            {
                return; // 押した瞬間に足りなければ、isDashingをtrueにせず終了
            }
        }

        isDashing = active;
    }

    void Update()
    {
        if (!isGameActive) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            // 適当なスコアでテスト
            FindObjectOfType<ResultManager>().ShowResult(10, 7, 2);
        }


        // --- ダッシュの有効判定 ---
        // 1. ボタンが押されている
        // 2. スタミナが完全に 0 になっていない
        bool isDashActive = isDashing && currentStamina > 0.1f;

        // もしスタミナが 0 になったら、強制的にダッシュ入力を解除する
        if (currentStamina <= 0)
        {
            isDashing = false;
        }

        // 各処理の実行
        HandleRotation();
        HandleMovement(isDashActive);
        HandleStamina(isDashActive);
        UpdateUI();
    }

    // 外部から動きを止めるための関数
    public void SetActive(bool active)
    {
        isGameActive = active;
        // 止める時に速度をリセット（CharacterControllerを使っている場合）
        if (!active)
        {
            // 必要に応じて物理挙動を止める処理を追加
        }
    }

    void HandleRotation()
    {
        // キーボード(Horizontal)とスマホ(mobileTurnInput)を合算
        float turn = Input.GetAxis("Horizontal") + mobileTurnInput;
        transform.Rotate(0, turn * turnSpeed * Time.deltaTime, 0);
    }

    void HandleMovement(bool isDashActive)
    {
        float speed = isDashActive ? forwardSpeed * dashMultiplier : forwardSpeed;

        Vector3 moveDirection = transform.forward * speed;
        if (!characterController.isGrounded) moveDirection.y = Physics.gravity.y;

        characterController.Move(moveDirection * Time.deltaTime);
    }

    void HandleStamina(bool isDashActive)
    {
        if (isDashActive)
        {
            currentStamina -= dashCost * Time.deltaTime;
        }
        else
        {
            currentStamina += regenRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);
    }

    void UpdateUI()
    {
        if (staminaSlider == null) return;

        staminaSlider.value = currentStamina;

        // スタミナが閾値（20%）を下回っているかどうか
        isStaminaLow = currentStamina < dashThreshold;

        // ゲージの色を変更（fillRectのImageコンポーネントを操作）
        Image fillImage = staminaSlider.fillRect.GetComponent<Image>();
        if (fillImage != null)
        {
            fillImage.color = isStaminaLow ? lowColor : normalColor;
        }
    }

    // --- リスポーン・衝突判定ロジック (変更なし) ---
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Tail"))
        {
            PlayerController victim = other.transform.root.GetComponent<PlayerController>();
            if (victim != null && victim != this && !victim.isDead && !victim.isInvincible)
            {
                victim.TakeTail();
                PlayerScore myScore = GetComponent<PlayerScore>();
                if (myScore != null) myScore.AddPoint(1);
            }
        }
    }

    public void TakeTail()
    {
        if (!isDead && !isInvincible) StartCoroutine(RespawnSequence());
    }

    private IEnumerator RespawnSequence()
    {
        isDead = true;
        isInvincible = true;
        if (visuals != null) visuals.SetActive(false);
        yield return new WaitForSeconds(respawnTime);

        characterController.enabled = false;
        transform.position = new Vector3(0f, 1f, 0f);
        transform.rotation = Quaternion.identity;
        yield return new WaitForEndOfFrame();
        characterController.enabled = true;

        if (visuals != null) visuals.SetActive(true);
        isDead = false;

        float elapsed = 0f;
        while (elapsed < invincibilityTime)
        {
            if (visuals != null) visuals.SetActive(!visuals.activeSelf);
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }
        visuals.SetActive(true);
        isInvincible = false;
    }
}