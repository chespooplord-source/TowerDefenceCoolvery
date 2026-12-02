using UnityEngine;

public class HouseController : MonoBehaviour
{
    private PeasantAI assignedPeasant;

    public PeasantAI AssignedPeasant => assignedPeasant;

    public void SetPeasant(PeasantAI peasant)
    {
        assignedPeasant = peasant;

        if (assignedPeasant == null)
            Debug.LogWarning("HouseController: крестьянин не назначен!");
    }

    private void OnMouseDown()
    {
        if (!GameManager.IsGameStarted || GameManager.IsGameOver)
            return;

        if (assignedPeasant == null)
        {
            Debug.LogWarning("У этого дома нет крестьянина!");
            return;
        }

        if (UnitSelectionManager.Instance != null)
        {
            UnitSelectionManager.Instance.SelectPeasant(assignedPeasant);
            Debug.Log("Выбран дом: " + gameObject.name);
        }
    }
}