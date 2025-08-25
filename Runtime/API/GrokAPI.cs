using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace YagizEraslan.Grok.Unity
{
    public class GrokAPI : IGrokAPI
    {
        private readonly GrokSettings settings;
        private const string BASE_URL = "https://api.x.ai/v1/chat/completions";

        public string ApiKey => settings.apiKey;

        public GrokAPI(GrokSettings settings)
        {
            this.settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        public async Task<ChatCompletionResponse> CreateChatCompletion(ChatCompletionRequest request)
        {
            ValidateRequest(request);

            string jsonPayload = JsonUtility.ToJson(request);
            
            using var www = new UnityWebRequest(BASE_URL, "POST")
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(jsonPayload)),
                downloadHandler = new DownloadHandlerBuffer(),
                timeout = 30
            };
            
            www.SetRequestHeader("Content-Type", "application/json");
            www.SetRequestHeader("Authorization", $"Bearer {settings.apiKey}");
            
            await www.SendWebRequest();
            
            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Grok API request failed: {www.error}");
                throw new Exception($"API Error: {www.error}");
            }
            
            var jsonResponse = www.downloadHandler.text;
            return JsonUtility.FromJson<ChatCompletionResponse>(jsonResponse);
        }

        private void ValidateRequest(ChatCompletionRequest request)
        {
            if (string.IsNullOrEmpty(settings.apiKey))
            {
                throw new Exception("API key is not set in GrokSettings");
            }

            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            if (string.IsNullOrEmpty(request.model))
            {
                throw new Exception("Model is required for API request");
            }

            if (request.messages == null || request.messages.Length == 0)
            {
                throw new Exception("At least one message is required for API request");
            }
        }
    }
}