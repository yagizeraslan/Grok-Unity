using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace YagizEraslan.Grok.Unity
{
    public class GrokChatController : IDisposable
    {
        private readonly GrokStreamingApi streamingApi;
        private readonly GrokAPI grokApi;
        private readonly GrokSettings settings;
        private readonly List<ChatMessage> history = new List<ChatMessage>();
        private readonly Action<ChatMessage, bool> onMessageUpdate;
        private readonly Action<string> onStreamingUpdate;
        private readonly string selectedModelName;
        private readonly bool useStreaming;

        private readonly StringBuilder currentStreamContent = new StringBuilder();
        private bool disposed = false;

        public GrokChatController(IGrokAPI api, string modelName, Action<ChatMessage, bool> messageCallback, Action<string> streamingCallback, bool useStreaming)
        {
            var concreteApi = api as GrokAPI;
            if (concreteApi == null)
            {
                Debug.LogError("GrokChatController requires GrokAPI instance, not just IGrokAPI interface!");
            }

            this.grokApi = concreteApi;
            this.settings = concreteApi.settings;
            this.streamingApi = new GrokStreamingApi();
            this.selectedModelName = modelName;
            this.onMessageUpdate = messageCallback;
            this.onStreamingUpdate = streamingCallback;
            this.useStreaming = useStreaming;
        }

        public void SendUserMessage(string userMessage)
        {
            if (string.IsNullOrWhiteSpace(userMessage))
            {
                Debug.LogWarning("User message is empty.");
                return;
            }

            var userChat = new ChatMessage
            {
                role = "user",
                content = userMessage
            };
            history.Add(userChat);
            TrimHistoryIfNeeded();
            onMessageUpdate?.Invoke(userChat, true);

            var request = new ChatCompletionRequest
            {
                model = selectedModelName,
                messages = history.ToArray(),
                stream = useStreaming,
                max_tokens = settings.defaultMaxTokens,
                temperature = settings.defaultTemperature
            };

            if (useStreaming)
            {
                currentStreamContent.Clear();

                // Create placeholder AI message in UI
                var aiMessage = new ChatMessage
                {
                    role = "assistant",
                    content = ""
                };
                onMessageUpdate?.Invoke(aiMessage, false);

                streamingApi.CreateChatCompletionStream(
                    request,
                    grokApi.ApiKey,
                    partialToken =>
                    {
                        currentStreamContent.Append(partialToken);
                        onStreamingUpdate?.Invoke(currentStreamContent.ToString());
                    },
                    () =>
                    {
                        // Streaming completed successfully
                        var completedMessage = new ChatMessage
                        {
                            role = "assistant",
                            content = currentStreamContent.ToString()
                        };

                        // Replace the empty placeholder message
                        if (history.Count > 0 && history[history.Count - 1].role == "assistant" && 
                            string.IsNullOrEmpty(history[history.Count - 1].content))
                        {
                            history[history.Count - 1] = completedMessage;
                        }
                        else
                        {
                            history.Add(completedMessage);
                        }
                        
                        Debug.Log("Streaming completed. Added response to history.");
                    },
                    error =>
                    {
                        Debug.LogError("Grok streaming error: " + error);
                        string errorMessage = "❌ Streaming Error: " + error;
                        
                        // Add error to current stream content
                        currentStreamContent.AppendLine(errorMessage);
                        onStreamingUpdate?.Invoke(currentStreamContent.ToString());
                        
                        // Add error message to history
                        var errorChatMessage = new ChatMessage
                        {
                            role = "assistant",
                            content = currentStreamContent.ToString()
                        };
                        
                        // Replace the empty message we added earlier
                        if (history.Count > 0 && history[history.Count - 1].role == "assistant" && 
                            string.IsNullOrEmpty(history[history.Count - 1].content))
                        {
                            history[history.Count - 1] = errorChatMessage;
                        }
                        else
                        {
                            history.Add(errorChatMessage);
                        }
                    });
            }
            else
            {
                HandleFullResponse(request);
            }
        }

        private async void HandleFullResponse(ChatCompletionRequest request)
        {
            try
            {
                var awaitedResponse = await grokApi.CreateChatCompletion(request);

                if (awaitedResponse != null && awaitedResponse.choices != null && awaitedResponse.choices.Length > 0)
                {
                    var aiMessage = awaitedResponse.choices[0].message ?? new ChatMessage
                    {
                        role = "assistant",
                        content = awaitedResponse.choices[0].delta?.content ?? ""
                    };
                    
                    history.Add(aiMessage);
                    TrimHistoryIfNeeded();
                    onMessageUpdate?.Invoke(aiMessage, false);
                }
                else
                {
                    Debug.LogWarning("No response choices received from Grok API.");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"Error while sending message to Grok API: {ex.Message}");
                
                // Add error message to UI
                var errorMessage = new ChatMessage
                {
                    role = "assistant",
                    content = $"❌ Error: {ex.Message}"
                };
                history.Add(errorMessage);
                onMessageUpdate?.Invoke(errorMessage, false);
            }
        }

        private void TrimHistoryIfNeeded()
        {
            // Keep history to a reasonable size to prevent memory issues
            if (history.Count > 50)
            {
                int messagesToRemove = history.Count - 30;
                history.RemoveRange(0, messagesToRemove);
                Debug.Log($"Chat history trimmed. Removed {messagesToRemove} old messages.");
            }
        }

        public void ClearHistory()
        {
            history.Clear();
            Debug.Log("Chat history cleared manually");
        }

        public int GetHistoryCount()
        {
            return history.Count;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposed)
            {
                if (disposing)
                {
                    // Clear message history to help with memory cleanup
                    history.Clear();
                    
                    // Clear current stream content
                    currentStreamContent.Clear();
                }
                
                disposed = true;
            }
        }

        ~GrokChatController()
        {
            Dispose(false);
        }
    }
}