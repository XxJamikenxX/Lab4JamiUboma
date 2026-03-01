using TMPro;
using UnityEngine;

public class TreasureBoxBehaviour : MonoBehaviour
{
    [SerializeField] private GemSpawner spawner;
    private CharacterController controller;
    private Vector3 moveInput;

    [Header("Movement")]
    public float moveSpeed = 3f;

    [Header("UI (drag TMP texts here)")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text statusText;

    private int score = 0;
    public bool IsGameOver { get; private set; }

    void Start()
    {
        controller = GetComponent<CharacterController>();
        score = 0;

        if (scoreText != null) scoreText.text = "Score: 0";
        if (statusText != null) statusText.text = "";
    }

    void Update()
    {
        if (IsGameOver) return;

        moveInput.x = Input.GetAxis("Horizontal") * moveSpeed * Time.deltaTime;
        moveInput.z = Input.GetAxis("Vertical") * moveSpeed * Time.deltaTime;

        controller.Move(moveInput);
    }

    // Works with CharacterController
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (IsGameOver) return;

        GameObject other = hit.gameObject;

        if (other.CompareTag("GemPickUp"))
        {
            int points = 0;
            var gem = other.GetComponent<GemBehaviour>();
            if (gem != null) points = gem.points;

            score += points;

            if (scoreText != null) scoreText.text = $"Score: {score}";
            if (statusText != null) statusText.text = "Gem Captured";

            Destroy(other);
        }
        else if (other.CompareTag("Decoy"))
        {
            if (statusText != null) statusText.text = "DECOY";
            Destroy(other);
        }
    }

    public void TriggerGameOver()
    {
        IsGameOver = true;
        if (statusText != null) statusText.text = "Gem Missed\nGAME OVER";
        if (spawner != null) spawner.StopSpawning();
        Time.timeScale = 0f;
    }
}