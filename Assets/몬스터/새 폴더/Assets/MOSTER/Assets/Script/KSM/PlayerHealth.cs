
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("체력 설정")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("체력 UI")]
    public Slider healthSlider;

    [Header("HUD 화면")]
    public GameObject hudCanvas;

    [Header("게임 오버 UI")]
    public GameObject gameOverPanel;

    [Header("효과음")]
    public AudioManager audioManager;

    [Header("피격 카메라 연출")]
    public FirstPersonCameraLook cameraLook;
    public float hitShakeIntensity = 1.5f;
    public float hitShakeDuration = 0.2f;

    private bool isDead = false;

    void Start()
    {
        Time.timeScale = 1f;
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (hudCanvas != null)
            hudCanvas.SetActive(true);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (cameraLook == null && Camera.main != null)
        {
            cameraLook =
                Camera.main.GetComponent<FirstPersonCameraLook>();
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead || currentHealth <= 0f || damage <= 0f)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();

        if (cameraLook != null)
        {
            cameraLook.ShakeCamera(
                hitShakeIntensity,
                hitShakeDuration
            );
        }

        if (audioManager != null)
        {
            if (currentHealth <= 0f)
                audioManager.PlaySFXByIndex(11);
            else
                audioManager.PlaySFXByIndex(9);
        }

        if (currentHealth <= 0f)
            Die();
    }

    public void Heal(float amount)
    {
        if (isDead || amount <= 0f)
            return;

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (healthSlider != null)
            healthSlider.value = currentHealth;
    }

    void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("GAME OVER!");

        // 위쪽 HUD 숨기기
        if (hudCanvas != null)
            hudCanvas.SetActive(false);

        // 게임 오버 화면 표시
        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);
        else
            Debug.LogError("GameOverPanel이 연결되지 않았습니다!");

        // 마우스 커서 표시
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // 게임 정지
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }
}
