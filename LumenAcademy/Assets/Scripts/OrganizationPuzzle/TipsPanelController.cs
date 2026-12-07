
using UnityEngine;
using TMPro;

public class TipsPanelController : MonoBehaviour
{
    [Header("UI References")]
    public GameObject tipsPanel;
    public TMP_Text tipsContent;
    public GameObject moreTipsButton;
    public GameObject previousTipsButton;

    private int currentTipPage = 0;

    private string[] tipPages =
    {
        // Page 1 - Discover the connections
        "Take a closer look at the objects on your desk...\n\n" +
        "1. The sealed letter is positioned between two larger magical belongings.\n" +
        "2. The purple potion bottle and the mounted mirror are on opposite sides of the letter.\n" +
        "3. The atom model and the eye charm share the same side of the desk.\n" +
        "4. Look for the objects that have reflective surfaces.",

        // Page 2 - Think about their relationships
        "Some objects may be more closely connected than you think...\n\n" +
        "5. The three reflective objects are spread across the desk rather than grouped together.\n" +
        "6. The small sword is placed near the round hand mirror.\n" +
        "7. The two potion bottles are separated, but belong to the same collection.\n" +
        "8. The eye charm is closer to the atom model than to the sealed letter.",

        // Page 3 - Pay attention to the details
        "Now take a closer look at the overall arrangement...\n\n" +
        "9. The red tube is one of the longest objects on the desk.\n" +
        "10. The green potion bottle is close to the red tube, but they have very different shapes.\n" +
        "11. The mounted mirror and the open compact mirror have different orientations.\n" +
        "12. Remember to check both the position and rotation of each object."
    };

    // Open Tips and start from the first page
    public void OpenTips()
    {
        currentTipPage = 0;
        tipsPanel.SetActive(true);
        ShowCurrentTips();
    }

    // Close Tips
    public void CloseTips()
    {
        tipsPanel.SetActive(false);
    }

    // Show the next page
    public void ShowMoreTips()
    {
        if (currentTipPage < tipPages.Length - 1)
        {
            currentTipPage++;
            ShowCurrentTips();
        }
    }

    // Return to the previous page
    public void ShowPreviousTips()
    {
        if (currentTipPage > 0)
        {
            currentTipPage--;
            ShowCurrentTips();
        }
    }

    // Update the text and button visibility
    private void ShowCurrentTips()
    {
        tipsContent.text = tipPages[currentTipPage];

        moreTipsButton.SetActive(
            currentTipPage < tipPages.Length - 1
        );

        previousTipsButton.SetActive(
            currentTipPage > 0
        );
    }
}
