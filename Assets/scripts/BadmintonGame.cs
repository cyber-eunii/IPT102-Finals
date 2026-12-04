using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class BadmintonGame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D shuttleRb;
    public Transform shuttleTransform;
    public Transform leftStickman;
    public Transform rightStickman;
    public Transform leftSpawnPoint;
    public Transform rightSpawnPoint;
    public TextMeshProUGUI scoreText;

    public float hitRange = 2.4f;
    public float horizontalSpeed = 7.5f;
    public float upwardVelocity = 6.5f;
    public float gravityScale = 0.65f;
    public float hitCooldown = 0.15f;

    private bool isLeftTurn = true;
    private int currentScore = 0;
    private float cooldownTimer = 0f;
    private bool isGameOver = false;

    void Start()
    {
        if (shuttleRb == null || shuttleTransform == null || leftStickman == null || rightStickman == null || leftSpawnPoint == null)
        {
            Debug.LogError("BadmintonGameManager is missing one or more Inspector references!");
            return;
        }
        shuttleRb.gravityScale = gravityScale;
        isLeftTurn = false;
        currentScore = 0;
        UpdateScoreUI();
        ResetShuttleToLeft();
    }

    void Update()
    {
        if (isGameOver) return;

        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        bool spacePressed = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;

        if (spacePressed && cooldownTimer <= 0f)
        {
            Debug.Log("Spacebar pressed. isLeftTurn " + isLeftTurn);
            TryHitShuttlecock();
        }
    }

    void TryHitShuttlecock()
    {
        Transform activeStickman = isLeftTurn ? leftStickman : rightStickman;
        float distance = Vector2.Distance(shuttleTransform.position, activeStickman.position);
        Debug.Log("Distance to active stickman: " + distance + " | hitRange: " + hitRange);

        if (distance <= hitRange)
        {
            float directionX = isLeftTurn ? 1f : -1f;

            shuttleRb.linearVelocity = Vector2.zero;
            shuttleRb.linearVelocity = new Vector2(directionX * horizontalSpeed, upwardVelocity);

            currentScore++;
            UpdateScoreUI();

            isLeftTurn = !isLeftTurn;
            cooldownTimer = hitCooldown;
            Debug.Log("Hit success. New score: " + currentScore);
        } else
        {
            Debug.Log("Out of hitRange. Shuttlecock was too far from active stickman.");
        }
    }

    void ResetShuttleToLeft()
    {
        shuttleTransform.position = leftSpawnPoint.position;
        shuttleRb.linearVelocity = new Vector2(horizontalSpeed * 0.6f, upwardVelocity * 0.7f);
    }

    void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Hits: " + currentScore;
        }
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Debug.Log("Game over. Final score: " + currentScore);

        PlayerPrefs.SetInt("LastScore", currentScore);
        int bestScore = PlayerPrefs.GetInt("BestScore", 0);
        if (currentScore > bestScore)
        {
            PlayerPrefs.SetInt("BestScore", currentScore);
        }
        PlayerPrefs.Save();

        SceneManager.LoadScene("Scene3");
    }
}
