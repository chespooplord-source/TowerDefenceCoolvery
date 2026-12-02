
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class LizardSpawner : MonoBehaviour
{
    [System.Serializable]
    public class WaveSettings
    {
        [Min(1)]
        public int enemyCount = 3;

        [Min(0.1f)]
        public float spawnInterval = 2f;
    }

    [Header("Lizard Prefab")]
    [SerializeField] private GameObject lizardPrefab;

    [Header("Castle")]
    [SerializeField] private CastleHealth castle;

    [Header("Spawn Position")]
    [SerializeField]
    private Vector2 spawnPosition = new Vector2(-8.066f, 0.357f);

    [Header("Wave Settings")]
    [SerializeField] private float firstWavePreparation = 10f;
    [SerializeField] private float timeBetweenWaves = 10f;

    [SerializeField]
    private WaveSettings[] waves =
    {
        new WaveSettings { enemyCount = 3, spawnInterval = 2.0f },
        new WaveSettings { enemyCount = 4, spawnInterval = 1.9f },
        new WaveSettings { enemyCount = 5, spawnInterval = 1.8f },
        new WaveSettings { enemyCount = 6, spawnInterval = 1.7f },
        new WaveSettings { enemyCount = 7, spawnInterval = 1.6f },
        new WaveSettings { enemyCount = 8, spawnInterval = 1.5f },
        new WaveSettings { enemyCount = 9, spawnInterval = 1.4f },
        new WaveSettings { enemyCount = 10, spawnInterval = 1.3f },
        new WaveSettings { enemyCount = 11, spawnInterval = 1.2f },
        new WaveSettings { enemyCount = 12, spawnInterval = 1.1f },
        new WaveSettings { enemyCount = 14, spawnInterval = 0.9f }
    };

    [Header("UI")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text countdownText;

    private readonly List<LizardEnemy> currentWaveEnemies =
        new List<LizardEnemy>();

    private readonly List<LizardEnemy> allSpawnedEnemies =
        new List<LizardEnemy>();

    private Coroutine wavesCoroutine;

    private void Start()
    {
        if (waveText != null)
            waveText.gameObject.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
    }

    public void StartWaves()
    {
        StopWaves();

        if (!GameManager.IsGameStarted || GameManager.IsGameOver)
            return;

        wavesCoroutine = StartCoroutine(RunWaves());
    }

    public void StopWaves()
    {
        if (wavesCoroutine != null)
        {
            StopCoroutine(wavesCoroutine);
            wavesCoroutine = null;
        }

        foreach (LizardEnemy enemy in allSpawnedEnemies)
        {
            if (enemy != null)
            {
                enemy.gameObject.SetActive(false);
                Destroy(enemy.gameObject);
            }
        }

        allSpawnedEnemies.Clear();
        currentWaveEnemies.Clear();

        if (waveText != null)
            waveText.gameObject.SetActive(false);

        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
    }

    private IEnumerator RunWaves()
    {
        if (lizardPrefab == null)
        {
            Debug.LogError("LizardSpawner: Не назначен Lizard Prefab!");
            yield break;
        }

        if (lizardPrefab.GetComponent<LizardEnemy>() == null)
        {
            Debug.LogError(
                "LizardSpawner: На Lizard Prefab отсутствует LizardEnemy!"
            );
            yield break;
        }

        if (castle == null)
        {
            Debug.LogError("LizardSpawner: Не назначен Castle!");
            yield break;
        }

        if (waveText != null)
            waveText.gameObject.SetActive(true);

        if (countdownText != null)
            countdownText.gameObject.SetActive(true);

        for (int i = 0; i < waves.Length; i++)
        {
            if (GameManager.IsGameOver || !GameManager.IsGameStarted)
                yield break;

            int waveNumber = i + 1;

            if (waveText != null)
                waveText.text = "Волна " + waveNumber + " / " + waves.Length;

            float preparationTime = i == 0
                ? firstWavePreparation
                : timeBetweenWaves;

            yield return Countdown(preparationTime);

            if (GameManager.IsGameOver || !GameManager.IsGameStarted)
                yield break;

            if (countdownText != null)
                countdownText.text = "НАСТУПЛЕНИЕ!";

            Debug.Log("Началась волна " + waveNumber);

            GameManager.Instance.PlayWaveSound();

            yield return SpawnWave(waves[i]);

            if (GameManager.IsGameOver || !GameManager.IsGameStarted)
                yield break;

            yield return WaitForWaveCompletion();

            if (GameManager.IsGameOver || !GameManager.IsGameStarted)
                yield break;

            GameManager.Instance.RegisterDefendedWave();

            Debug.Log("Волна " + waveNumber + " успешно отбита!");

            if (countdownText != null)
                countdownText.text = "Волна отбита!";
        }

        if (GameManager.IsGameOver || !GameManager.IsGameStarted)
            yield break;

        if (waveText != null)
            waveText.text = "Все волны завершены!";

        if (countdownText != null)
            countdownText.text = "ПОБЕДА!";

        Debug.Log("Все волны успешно завершены!");

        GameManager.Instance.WinGame();

        wavesCoroutine = null;
    }

    private IEnumerator Countdown(float duration)
    {
        float remaining = duration;

        while (remaining > 0f &&
               GameManager.IsGameStarted &&
               !GameManager.IsGameOver)
        {
            if (countdownText != null)
            {
                countdownText.text =
                    "До следующей волны: " + Mathf.CeilToInt(remaining);
            }

            remaining -= Time.deltaTime;
            yield return null;
        }

        if (GameManager.IsGameStarted && !GameManager.IsGameOver)
        {
            if (countdownText != null)
                countdownText.text = "До следующей волны: 0";
        }
    }

    private IEnumerator SpawnWave(WaveSettings settings)
    {
        currentWaveEnemies.Clear();

        for (int i = 0; i < settings.enemyCount; i++)
        {
            if (GameManager.IsGameOver || !GameManager.IsGameStarted)
                yield break;

            Vector3 position = new Vector3(
                spawnPosition.x,
                spawnPosition.y,
                0f
            );

            GameObject newLizard = Instantiate(
                lizardPrefab,
                position,
                Quaternion.identity
            );

            LizardEnemy enemy = newLizard.GetComponent<LizardEnemy>();

            enemy.SetCastle(castle);

            currentWaveEnemies.Add(enemy);
            allSpawnedEnemies.Add(enemy);

            Debug.Log("Появилась ящерица " + (i + 1));

            if (i < settings.enemyCount - 1)
                yield return WaitWhilePlaying(settings.spawnInterval);
        }
    }

    private IEnumerator WaitForWaveCompletion()
    {
        while (GameManager.IsGameStarted && !GameManager.IsGameOver)
        {
            bool allDestroyed = true;

            foreach (LizardEnemy enemy in currentWaveEnemies)
            {
                if (enemy != null)
                {
                    allDestroyed = false;
                    break;
                }
            }

            if (allDestroyed)
                break;

            yield return null;
        }
    }

    private IEnumerator WaitWhilePlaying(float duration)
    {
        float remaining = duration;

        while (remaining > 0f &&
               GameManager.IsGameStarted &&
               !GameManager.IsGameOver)
        {
            remaining -= Time.deltaTime;
            yield return null;
        }
    }

    private void OnValidate()
    {
        firstWavePreparation = Mathf.Max(0f, firstWavePreparation);
        timeBetweenWaves = Mathf.Max(0f, timeBetweenWaves);
    }
}
