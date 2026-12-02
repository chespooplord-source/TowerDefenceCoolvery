
using UnityEngine;
using TMPro;
using System.Collections;

public class GameSpeedController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text speedText;

    private readonly float[] speedLevels = { 1f, 2f, 4f };
    private int currentSpeedIndex = 0;

    private GameObject speedButton;

    private void Start()
    {
        speedButton = speedText != null
            ? speedText.transform.parent.gameObject
            : gameObject;

        speedButton.SetActive(false);

        Time.timeScale = 1f;
        ApplySpeed();

        StartCoroutine(WaitForGameStart());
    }

    private IEnumerator WaitForGameStart()
    {
        while (!GameManager.IsGameStarted)
            yield return null;

        speedButton.SetActive(true);
    }

    public void ChangeSpeed()
    {
        currentSpeedIndex++;

        if (currentSpeedIndex >= speedLevels.Length)
            currentSpeedIndex = 0;

        ApplySpeed();
    }

    private void ApplySpeed()
    {
        float speed = speedLevels[currentSpeedIndex];
        Time.timeScale = speed;

        if (speedText != null)
            speedText.text = speed.ToString("0") + "x";
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }
}
