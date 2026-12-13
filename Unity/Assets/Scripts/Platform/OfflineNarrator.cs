using UnityEngine;

namespace EmirAli.Kesif
{
    // Uses Android's installed system TTS when available; all prompts remain visible as text.
    public sealed class OfflineNarrator : MonoBehaviour
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private AndroidJavaObject tts;
        private bool ready;
        private string pendingText;
        private sealed class InitListener : AndroidJavaProxy
        {
            private readonly OfflineNarrator owner;
            public InitListener(OfflineNarrator narrator)
                : base("android.speech.tts.TextToSpeech$OnInitListener") { owner = narrator; }
            public void onInit(int status) { owner.OnTtsReady(status == 0); }
        }

        private void Awake()
        {
            try
            {
                using (var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
                using (var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity"))
                    tts = new AndroidJavaObject("android.speech.tts.TextToSpeech", activity,
                        new InitListener(this));
            }
            catch (System.Exception e) { Debug.LogWarning("System TTS unavailable: " + e.Message); }
        }

        private void OnTtsReady(bool success)
        {
            ready = success;
            if (!ready || tts == null) return;
            try
            {
                using (var locale = new AndroidJavaClass("java.util.Locale"))
                {
                    var turkish = locale.CallStatic<AndroidJavaObject>("forLanguageTag", "tr-TR");
                    int result = tts.Call<int>("setLanguage", turkish);
                    if (result < 0) ready = false;
                }
            }
            catch { ready = false; }
            if (ready && !string.IsNullOrWhiteSpace(pendingText))
            {
                string queued = pendingText;
                pendingText = null;
                Speak(queued);
            }
        }

        public void Speak(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            if (!ready || tts == null)
            {
                pendingText = text;
                return;
            }
            try { tts.Call<int>("speak", text, 0, null, "emir-ali-prompt"); }
            catch (System.Exception e) { Debug.LogWarning("TTS speak failed: " + e.Message); }
        }

        public void Stop()
        {
            pendingText = null;
            if (tts != null) tts.Call<int>("stop");
        }

        private void OnDestroy()
        {
            if (tts == null) return;
            try { tts.Call<int>("stop"); tts.Call<int>("shutdown"); tts.Dispose(); }
            catch { }
            tts = null;
        }
#else
        public void Speak(string text) { if (!string.IsNullOrWhiteSpace(text)) Debug.Log("Narration: " + text); }
        public void Stop() { }
#endif
    }
}