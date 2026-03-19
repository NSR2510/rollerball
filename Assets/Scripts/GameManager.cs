using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject collectiblePrefab;

    [Header("Spawn Area (Yellow Plane)")]
    public Transform groundPlane;
    public LayerMask groundMask = ~0;
    public float spawnHeight = 5f;
    public float edgePadding = 0.5f;
    public float minSeparation = 1.2f;
    public int maxSpawnAttemptsPerItem = 40;

    [Header("Round Settings")]
    public int minCollectibles = 4;
    public int maxCollectibles = 10;

    [Header("Timer")]
    public float secondsPerCollectible = 2f;

    [Header("UI")]
    public TextMeshProUGUI countText;
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI scoreText;

    [Header("Lose Menu")]
    public LoseMenuController loseMenu; // drag LosePanel (with LoseMenuController) here
    public MonoBehaviour movementScriptToDisable; // drag BallController here (optional)

    private int targetCount;
    private int collectedCount;
    private float timeRemaining;
    private bool gameOver;

    private int score;

    private readonly List<GameObject> spawned = new();
    private readonly List<Vector3> usedPositions = new();

    void Start()
    {
        score = 0;
        StartNewRound();
        UpdateUI();

        if (loseMenu != null)
            loseMenu.gameObject.SetActive(false);
    }

    void Update()
    {
        if (gameOver) return;

        timeRemaining -= Time.deltaTime;
        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            GameOver();
        }

        UpdateUI();
    }

    public void RegisterCollectibleCollected()
    {
        if (gameOver) return;

        score++;
        collectedCount++;

        if (collectedCount >= targetCount)
        {
            StartNewRound();
        }
        else
        {
            UpdateUI();
        }
    }

    private void StartNewRound()
    {
        ClearSpawned();

        targetCount = Random.Range(minCollectibles, maxCollectibles + 1);
        collectedCount = 0;

        timeRemaining = secondsPerCollectible * targetCount;

        SpawnCollectiblesOnPlane(targetCount);
        UpdateUI();
    }

    private float GetCollectibleYOffset()
    {
        if (collectiblePrefab == null) return 0.5f;

        Renderer r = collectiblePrefab.GetComponentInChildren<Renderer>();
        if (r != null) return r.bounds.extents.y;

        Collider c = collectiblePrefab.GetComponentInChildren<Collider>();
        if (c != null) return c.bounds.extents.y;

        return 0.5f;
    }

    private void SpawnCollectiblesOnPlane(int count)
    {
        if (collectiblePrefab == null)
        {
            Debug.LogError("GameManager: collectiblePrefab is not assigned.");
            return;
        }

        if (groundPlane == null)
        {
            Debug.LogError("GameManager: groundPlane is not assigned.");
            return;
        }

        Renderer planeRenderer = groundPlane.GetComponent<Renderer>();
        if (planeRenderer == null)
        {
            Debug.LogError("GameManager: groundPlane has no Renderer. Can't determine bounds.");
            return;
        }

        Bounds b = planeRenderer.bounds;
        float minX = b.min.x + edgePadding;
        float maxX = b.max.x - edgePadding;
        float minZ = b.min.z + edgePadding;
        float maxZ = b.max.z - edgePadding;

        float yOffset = GetCollectibleYOffset();
        usedPositions.Clear();

        for (int i = 0; i < count; i++)
        {
            bool placed = false;

            for (int attempt = 0; attempt < maxSpawnAttemptsPerItem; attempt++)
            {
                float x = Random.Range(minX, maxX);
                float z = Random.Range(minZ, maxZ);

                Vector3 rayOrigin = new Vector3(x, b.max.y + spawnHeight, z);

                if (!Physics.Raycast(rayOrigin, Vector3.down, out RaycastHit hit, spawnHeight * 3f, groundMask))
                    continue;

                Vector3 pos = hit.point;
                pos.y += yOffset;

                bool tooClose = false;
                for (int p = 0; p < usedPositions.Count; p++)
                {
                    if (Vector3.Distance(pos, usedPositions[p]) < minSeparation)
                    {
                        tooClose = true;
                        break;
                    }
                }
                if (tooClose) continue;

                // IMPORTANT CHANGE: rotate coin upright (X=90) instead of Quaternion.identity
                GameObject obj = Instantiate(collectiblePrefab, pos, Quaternion.Euler(90f, 0f, 0f));

                obj.tag = "Collectible";
                spawned.Add(obj);
                usedPositions.Add(pos);

                placed = true;
                break;
            }

            if (!placed)
            {
                Debug.LogWarning($"GameManager: Could not place collectible #{i + 1}. Try lowering minSeparation or increasing plane size.");
            }
        }
    }

    private void ClearSpawned()
    {
        for (int i = 0; i < spawned.Count; i++)
        {
            if (spawned[i] != null) Destroy(spawned[i]);
        }
        spawned.Clear();
    }

    private void GameOver()
    {
        gameOver = true;
        Debug.LogWarning("You Lost!");
        UpdateUI();

        if (movementScriptToDisable != null)
            movementScriptToDisable.enabled = false;

        if (loseMenu != null)
            loseMenu.Show(score);
        else
            Debug.LogWarning("GameManager: loseMenu is not assigned.");
    }

    private void UpdateUI()
    {
        if (countText != null)
            countText.text = $"{collectedCount}/{targetCount}";

        if (timerText != null)
            timerText.text = $"Time: {timeRemaining:0.0}";

        if (scoreText != null)
            scoreText.text = $"Score: {score}";
    }
}