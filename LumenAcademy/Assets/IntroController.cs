
using UnityEngine;

public class IntroController : MonoBehaviour
{
    public GameObject introPanel;
    public GameObject startPanel;

    public void ContinueToStart()
    {
        introPanel.SetActive(false);
        startPanel.SetActive(true);
    }
}
