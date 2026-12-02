
using UnityEngine;

public class ExchangeUI : MonoBehaviour
{
    [Header("Exchange Window")]
    [SerializeField] private GameObject exchangePanel;

    private void Start()
    {
        if (exchangePanel != null)
            exchangePanel.SetActive(false);
        else
            Debug.LogError("ExchangeUI: Не назначена ExchangePanel!");
    }

    public void ToggleExchange()
    {
        if (!GameManager.IsGameStarted || GameManager.IsGameOver)
            return;

        if (exchangePanel != null)
            exchangePanel.SetActive(!exchangePanel.activeSelf);
    }

    public void Exchange100()
    {
        Exchange(100, 10);
    }

    public void Exchange250()
    {
        Exchange(250, 25);
    }

    public void Exchange500()
    {
        Exchange(500, 50);
    }

    private void Exchange(int wheatCost, int coinsReward)
    {
        if (GameManager.Instance == null)
            return;

        GameManager.Instance.TryExchangeWheatForCoins(wheatCost, coinsReward);
    }
}
