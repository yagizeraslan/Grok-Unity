using UnityEngine;

namespace YagizEraslan.Grok.Unity
{
    [CreateAssetMenu(fileName = "GrokSettings", menuName = "Grok/Settings")]
    public class GrokSettings : ScriptableObject
    {
        [Header("API Configuration")]
        [Tooltip("Your Grok API Key (used at runtime)")]
        public string apiKey = "";
        
        [Header("Default Parameters")]
        [Tooltip("Default model to use for API requests")]
        public GrokModel defaultModel = GrokModel.Grok_1;
        
        [Tooltip("Default temperature for API requests")]
        [Range(0f, 1f)]
        public float defaultTemperature = 0.7f;
        
        [Tooltip("Default max tokens for API requests")]
        [Range(1, 4000)]
        public int defaultMaxTokens = 1000;
        
        [Tooltip("Whether to use streaming by default")]
        public bool useStreaming = true;
    }
}