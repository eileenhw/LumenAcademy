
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
        // Page 1
        "Here are some tips to help you organize your desk!\n\n" +
        "1. Start with the sealed letter near the center.\n" +
        "2. Look for the compact mirror in the upper-left area.\n" +
        "3. The mounted mirror belongs near the upper-right area.",

        // Page 2
        "4. The three reflective objects are spread across the desk.\n" +
        "5. The letter and illustrated papers form a loose group on the right.\n" +
        "6. Look for the eye charm near the letter.",

        // Page 3
        "7. The atom model belongs on the left side, below the compact mirror.\n" +
        "8. The round hand mirror is in the lower half of the desk.\n" +
        "9. A small potion bottle belongs near the bottom, between other objects."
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
