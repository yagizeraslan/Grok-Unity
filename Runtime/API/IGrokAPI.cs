using System.Threading.Tasks;

namespace YagizEraslan.Grok.Unity
{
    public interface IGrokAPI
    {
        string ApiKey { get; }
        Task<ChatCompletionResponse> CreateChatCompletion(ChatCompletionRequest request);
    }
}