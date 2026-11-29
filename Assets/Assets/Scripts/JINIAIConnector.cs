using UnityEngine;
using UnityEngine.Networking;
using System.Collections;

public class JINIAIConnector : MonoBehaviour
{
    [Header("AI Backend")]
    public string backendURL;

    [Header("Response")]
    public JINIOverlayController overlay;

    [System.Serializable]
    public class PromptRequest
    {
        public string prompt;
    }

    [System.Serializable]
    public class AIResponse
    {
        public string response;
    }

    public void SendPrompt(string prompt)
    {
        if (string.IsNullOrWhiteSpace(backendURL))
        {
            Debug.LogWarning("JINI AI backend URL is not configured.");
            return;
        }

        StartCoroutine(SendRequest(prompt));
    }

    private IEnumerator SendRequest(string prompt)
    {
        PromptRequest requestData = new PromptRequest();
        requestData.prompt = prompt;

        string json = JsonUtility.ToJson(requestData);

        using (UnityWebRequest request =
            new UnityWebRequest(backendURL, "POST"))
        {
            byte[] body = System.Text.Encoding.UTF8.GetBytes(json);

            request.uploadHandler = new UploadHandlerRaw(body);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                AIResponse result =
                    JsonUtility.FromJson<AIResponse>(
                        request.downloadHandler.text
                    );

                if (overlay != null && result != null)
                    overlay.SetStatus(result.response);
            }
            else
            {
                Debug.LogError("JINI AI connection failed: " +
                    request.error);
            }
        }
    }
}