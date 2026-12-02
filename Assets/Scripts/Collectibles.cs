using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Collectibles : MonoBehaviour
{
    public static Collectibles instance;

    [Header("Spawner Settings (Enable only on Collectibles parent)")]
    [SerializeField] private bool isSpawner = false;
    [SerializeField] private GameObject[] collectiblePrefabs;
    [SerializeField] private float minSpawnX = -5f;
    [SerializeField] private float maxSpawnX = 25f;
    [SerializeField] private float groundY = -3.5f;
    [SerializeField] private float minSpawnInterval = 2f;
    [SerializeField] private float maxSpawnInterval = 5f;
    [SerializeField] private int maxActiveCollectibles = 8;
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private int initialSpawnCount = 4;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float minDistanceFromPlayer = 2.5f;

    [Header("UI & Audio (Assign on Collectibles parent)")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private AudioClip pickupSound;

    [Header("Item Settings (For individual collectible prefabs)")]
    [SerializeField] private int pointValue = 1;

    private int collectedCount = 0;
    private readonly List<GameObject> activeCollectibles = new List<GameObject>();

    private void Awake()
    {
        if (isSpawner)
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
    }

    private void Start()
    {
        if (!isSpawner) return;

        UpdateCounterUI();

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.Find("Players");
            if (playerObj != null) playerTransform = playerObj.transform;
        }

        if (spawnOnStart)
        {
            for (int i = 0; i < initialSpawnCount; i++)
            {
                SpawnRandomCollectible();
            }
        }

        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            activeCollectibles.RemoveAll(item => item == null);

            if (activeCollectibles.Count < maxActiveCollectibles)
            {
                SpawnRandomCollectible();
            }
        }
    }

    public void SpawnRandomCollectible()
    {
        if (collectiblePrefabs == null || collectiblePrefabs.Length == 0) return;

        float spawnX = GetValidSpawnX();
        Vector3 spawnPosition = new Vector3(spawnX, groundY, 0f);

        int randomIndex = Random.Range(0, collectiblePrefabs.Length);
        GameObject selectedPrefab = collectiblePrefabs[randomIndex];

        if (selectedPrefab != null)
        {
            GameObject spawned = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity, transform);
            activeCollectibles.Add(spawned);
        }
    }

    private float GetValidSpawnX()
    {
        for (int attempt = 0; attempt < 15; attempt++)
        {
            float candidateX = Random.Range(minSpawnX, maxSpawnX);

            if (playerTransform == null || Mathf.Abs(candidateX - playerTransform.position.x) >= minDistanceFromPlayer)
            {
                return candidateX;
            }
        }

        return Random.Range(minSpawnX, maxSpawnX);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSpawner) return;

        if (other.CompareTag("Player"))
        {
            if (instance != null)
            {
                instance.AddScore(pointValue);
            }

            Destroy(gameObject);
        }
    }

    public void AddScore(int amount)
    {
        collectedCount += amount;
        UpdateCounterUI();

        if (SoundManager.instance != null && pickupSound != null)
        {
            SoundManager.instance.PlaySoundFXClip(pickupSound, transform, 1f);
        }
    }

    private void UpdateCounterUI()
    {
        if (counterText != null)
        {
            counterText.text = collectedCount.ToString();
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!isSpawner) return;

        Gizmos.color = Color.green;
        Vector3 leftPoint = new Vector3(minSpawnX, groundY, 0f);
        Vector3 rightPoint = new Vector3(maxSpawnX, groundY, 0f);
        Gizmos.DrawLine(leftPoint, rightPoint);
        Gizmos.DrawSphere(leftPoint, 0.2f);
        Gizmos.DrawSphere(rightPoint, 0.2f);
    }
}