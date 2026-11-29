using UnityEngine;
using UnityEngine.UI;

public class JINIPromptController : MonoBehaviour
{
    [Header("User Input")]
    public InputField promptInput;

    [Header("JINI Components")]
    public JINIOverlayController overlay;
    public JINIController jini;

    public void SubmitPrompt()
    {
        if (promptInput == null)
            return;

        string prompt = promptInput.text.Trim();

        if (string.IsNullOrEmpty(prompt))
            return;

        Debug.Log("User instruction: " + prompt);

        if (overlay != null)
        {
            overlay.ShowOverlay();
            overlay.SetStatus("JINI is understanding your request...");
        }

        if (jini != null)
            jini.StartFlight();

        promptInput.text = "";

        // AI task execution will be connected here later.
    }
}