using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemys : MonoBehaviour
{
    [Header("Spawner Settings (Enable only on the Enemys parent manager)")]
    [SerializeField] private bool isSpawner = false;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private float minSpawnX = -5f;
    [SerializeField] private float maxSpawnX = 25f;
    [SerializeField] private float groundY = -2.5f;
    [SerializeField] private float minSpawnInterval = 2f;
    [SerializeField] private float maxSpawnInterval = 5f;
    [SerializeField] private int maxActiveEnemies = 6;
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private int initialSpawnCount = 3;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float minDistanceFromPlayer = 4f;

    [Header("Interaction Settings (For individual enemies)")]
    [SerializeField] private string enemyTypeName;
    [SerializeField] private GameObject interactionPrompt;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;

    private bool playerInRange;
    private readonly List<GameObject> activeEnemies = new List<GameObject>();

    private void Start()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }

        if (isSpawner)
        {
            if (playerTransform == null)
            {
                GameObject playerObj = GameObject.Find("Players");
                if (playerObj != null) playerTransform = playerObj.transform;
            }

            if (spawnOnStart)
            {
                for (int i = 0; i < initialSpawnCount; i++)
                {
                    SpawnRandomEnemy();
                }
            }

            StartCoroutine(SpawnRoutine());
        }
    }

    private void Update()
    {
        if (isSpawner) return;

        if (playerInRange && Input.GetKeyDown(interactionKey))
        {
            Interact();
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);

            activeEnemies.RemoveAll(enemy => enemy == null);

            if (activeEnemies.Count < maxActiveEnemies)
            {
                SpawnRandomEnemy();
            }
        }
    }

    public void SpawnRandomEnemy()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0) return;

        float spawnX = GetValidSpawnX();
        Vector3 spawnPosition = new Vector3(spawnX, groundY, 0f);

        int randomIndex = Random.Range(0, enemyPrefabs.Length);
        GameObject selectedPrefab = enemyPrefabs[randomIndex];

        if (selectedPrefab != null)
        {
            GameObject spawned = Instantiate(selectedPrefab, spawnPosition, Quaternion.identity, transform);
            activeEnemies.Add(spawned);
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
            playerInRange = true;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(true);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (isSpawner) return;

        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }

            if (BattlePrompt.instance != null)
            {
                BattlePrompt.instance.OnCancelClicked();
            }
        }
    }

    private void Interact()
    {
        if (BattlePrompt.instance != null)
        {
            string cleanName = string.IsNullOrEmpty(enemyTypeName)
                ? gameObject.name.Replace("(Clone)", "").Trim()
                : enemyTypeName;

            BattlePrompt.instance.OpenPrompt(cleanName);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (!isSpawner) return;

        Gizmos.color = Color.red;
        Vector3 leftPoint = new Vector3(minSpawnX, groundY, 0f);
        Vector3 rightPoint = new Vector3(maxSpawnX, groundY, 0f);
        Gizmos.DrawLine(leftPoint, rightPoint);
        Gizmos.DrawSphere(leftPoint, 0.2f);
        Gizmos.DrawSphere(rightPoint, 0.2f);
    }
}