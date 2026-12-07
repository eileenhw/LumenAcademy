
using UnityEngine;
using UnityEngine.SceneManagement;

public class CompletedPanelController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject completedPanel;

    private bool isCompleted = false;

    private void Start()
    {
        completedPanel.SetActive(false);
    }

    public void ShowCompleted()
    {
        if (isCompleted)
        {
            return;
        }

        isCompleted = true;
        completedPanel.SetActive(true);
    }

    public void ReturnToMap()
    {
        SceneManager.LoadScene("Map Whitebox");
    }
}
