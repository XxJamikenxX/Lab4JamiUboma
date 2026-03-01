using UnityEngine;

public class GroundTrigger : MonoBehaviour
{
    private TreasureBoxBehaviour treasureBox;

    private void Awake()
    {
        treasureBox = FindFirstObjectByType<TreasureBoxBehaviour>();
        if (treasureBox == null)
            Debug.LogError("GroundTrigger: TreasureBoxBehaviour not found in scene!");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (treasureBox == null || treasureBox.IsGameOver) return;

        if (other.CompareTag("GemPickUp"))
        {
            Destroy(other.gameObject);          // despawn the gem
            treasureBox.TriggerGameOver();      // stop game + show message
        }
        else if (other.CompareTag("Decoy"))
        {
            Destroy(other.gameObject);          // decoys despawn
        }
    }
}