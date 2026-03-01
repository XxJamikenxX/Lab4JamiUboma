using System.Collections;
using UnityEngine;

public class GemSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject gemA;
    [SerializeField] private GameObject gemB;
    [SerializeField] private GameObject decoy;

    [Header("Spawn Area")]
    [SerializeField] private float minX = -7f;
    [SerializeField] private float maxX = 7f;
    [SerializeField] private float spawnY = 10f;
    [SerializeField] private float spawnZ = 0f;

    [Header("Timing")]
    [SerializeField] private float startInterval = 1.2f;
    [SerializeField] private float minInterval = 0.45f;
    [SerializeField] private float difficultyRampSeconds = 45f;

    [Header("Spawn Weights")]
    [Range(0f, 1f)]
    [SerializeField] private float probDecoy = 0.20f;
    [Range(0f, 1f)]
    [SerializeField] private float probGemA = 0.50f; // GemB gets the remaining

    [Header("Optional Limits")]
    [SerializeField] private int maxAliveObjects = 25;

    private bool isRunning = true;
    private float elapsed = 0f;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private void Update()
    {
        if (!isRunning) return;
        elapsed += Time.deltaTime;
    }

    private IEnumerator SpawnLoop()
    {
        while (isRunning)
        {
            if (maxAliveObjects > 0)
            {
                int alive = GameObject.FindGameObjectsWithTag("GemPickUp").Length
                          + GameObject.FindGameObjectsWithTag("Decoy").Length;

                if (alive >= maxAliveObjects)
                {
                    yield return new WaitForSeconds(0.2f);
                    continue;
                }
            }

            SpawnOne();

            float t = Mathf.Clamp01(elapsed / Mathf.Max(1f, difficultyRampSeconds));
            float interval = Mathf.Lerp(startInterval, minInterval, t);

            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnOne()
    {
        GameObject prefab = ChoosePrefab();
        if (prefab == null) return;

        float x = Random.Range(minX, maxX);
        Vector3 pos = new Vector3(x, spawnY, spawnZ);

        Instantiate(prefab, pos, Quaternion.identity);
    }

    private GameObject ChoosePrefab()
    {
        float r = Random.value;

        if (r < probDecoy) return decoy;

        // remaining range (1 - probDecoy)
        float r2 = (r - probDecoy) / Mathf.Max(0.0001f, 1f - probDecoy);

        if (r2 < probGemA) return gemA;
        return gemB;
    }

    public void StopSpawning()
    {
        isRunning = false;
    }
}