using UnityEngine;

public class MenuToggle : MonoBehaviour
{
    public GameObject menuPanel;

    void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
    }

    public void ToggleMenu()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(!menuPanel.activeSelf);
        }
    }
}
