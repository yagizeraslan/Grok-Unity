#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace YagizEraslan.Grok.Unity
{
    public class GrokSettingsEditor : EditorWindow
    {
        private string apiKey = "";

        [MenuItem("Grok/Settings")]
        public static void ShowWindow()
        {
            GetWindow<GrokSettingsEditor>("Grok Settings");
        }

        private void OnEnable()
        {
            apiKey = EditorPrefs.GetString("GrokAPIKey", "");
        }

        private void OnGUI()
        {
            GUILayout.Label("Editor-only Dev API Key", EditorStyles.boldLabel);
            apiKey = EditorGUILayout.TextField("API Key", apiKey);

            if (GUILayout.Button("Save"))
            {
                EditorPrefs.SetString("GrokAPIKey", apiKey);
                Debug.Log("Grok API key saved for editor testing.");
            }

            EditorGUILayout.HelpBox("API Key is stored securely in EditorPrefs and will not be included in builds.\
For runtime builds, create a GrokSettings ScriptableObject asset instead.", MessageType.Info);
        }
    }
}
#endif