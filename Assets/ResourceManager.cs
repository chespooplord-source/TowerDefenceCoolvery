using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    // Статическая ссылка, чтобы любой скрипт мог легко получить доступ: ResourceManager.Instance
    public static ResourceManager Instance { get; private set; }

    [Header("Wheat Economy")]
    [SerializeField] private int wheatCount = 0; // Начинаем с 0 пшена

    public int WheatCount => wheatCount;

    void Awake()
    {
        // Настройка синглтона
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Метод для добавления пшена
    public void AddWheat(int amount)
    {
        wheatCount += amount;
        Debug.Log($"Пшено добавлено! Текущее количество: {wheatCount}");

        // Тут в будущем можно вызвать обновление UI текста (например, ТМР текста, который у тебя на Canvas)
    }
}
