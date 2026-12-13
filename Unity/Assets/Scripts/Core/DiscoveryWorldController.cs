using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace EmirAli.Kesif
{
    public sealed class DiscoveryWorldController : MonoBehaviour
    {
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text selectedWorldLabel;
        [SerializeField] private Text profileSummaryLabel;
        [SerializeField] private GameObject activityPanel;
        [SerializeField] private ActivityGameController activityController;
        [SerializeField] private OfflineNarrator narrator;

        private static readonly string[] ModuleIds =
        {
            "language", "self-care", "animals", "professions", "colors-shapes",
            "math", "logic", "art", "music", "english", "science-space", "health",
            "social-emotional", "school-readiness", "stories-values", "traffic-safety",
            "environment", "motor-skills", "family-life", "reading-culture"
        };

        private string selectedModuleId = "animals";
        private GameObject returnFocus;
        private string lastProfileId;
        private int currentActivityIndex;
        private bool usingStarterFallback;
        private readonly List<ActivityDefinition> currentActivities = new List<ActivityDefinition>();
        private readonly ChildProfileService profileService = new ChildProfileService();

        private void Start()
        {
            if (activityController != null) activityController.NextRequested += AdvanceActivity;
            var loader = new ContentCatalogLoader();
            var modules = loader.LoadModules();
            int playableCount = 0;
            if (modules != null && modules.modules != null)
            {
                foreach (var module in modules.modules)
                {
                    ActivityFile file = loader.LoadModule(module.id);
                    if (file == null || file.activities == null) continue;
                    foreach (var activity in file.activities)
                        if (activity != null && activity.IsPlayableOffline()) playableCount++;
                }
            }
            int moduleCount = modules != null && modules.modules != null ? modules.modules.Count : 0;
            RefreshProfileSummary();
            if (statusLabel != null)
                statusLabel.text = moduleCount + " eğitim dünyası ve " + playableCount +
                    " çevrimdışı mini etkinlik hazır. Haydi keşfedelim!";
            if (narrator != null) narrator.Speak("Merhaba kaşif! Emir Ali ile keşif dünyasına hoş geldin.");
        }

        private void OnDestroy()
        {
            if (activityController != null) activityController.NextRequested -= AdvanceActivity;
        }

        public void SelectIsland(string islandId, string displayName)
        {
            int index;
            if (int.TryParse(islandId.Replace("world-", ""), out index) &&
                index >= 1 && index <= ModuleIds.Length)
                selectedModuleId = ModuleIds[index - 1];

            if (selectedWorldLabel != null) selectedWorldLabel.text = displayName;
            if (statusLabel != null)
                statusLabel.text = displayName + " adası seçildi. Hazırsan etkinliğe başlayabilirsin!";
            if (narrator != null) narrator.Speak(displayName);
        }

        public void OpenActivity()
        {
            if (activityPanel == null || activityController == null)
            {
                SetStatus("Etkinlik ekranı hazırlanamadı. Lütfen uygulamayı yeniden başlat.");
                return;
            }

            ChildProfile profile = profileService.GetActiveOrCreate();
            currentActivities.Clear();
            ActivityFile file = new ContentCatalogLoader().LoadModule(selectedModuleId);
            if (file != null && file.activities != null)
            {
                foreach (ActivityDefinition activity in file.activities)
                    if (activity != null && activity.IsPlayableOffline() &&
                        activity.IsSuitableForAge(profile.age))
                        currentActivities.Add(activity);
            }

            usingStarterFallback = currentActivities.Count == 0;
            currentActivityIndex = 0;
            if (!usingStarterFallback && !string.IsNullOrWhiteSpace(profile.lastActivityId))
            {
                int lastCompleted = currentActivities.FindIndex(x => x.id == profile.lastActivityId);
                if (lastCompleted >= 0 && lastCompleted + 1 < currentActivities.Count)
                    currentActivityIndex = lastCompleted + 1;
            }
            returnFocus = EventSystem.current == null ? null : EventSystem.current.currentSelectedGameObject;
            activityPanel.SetActive(true);

            if (usingStarterFallback)
            {
                activityController.Configure(StarterActivityCatalog.Get(selectedModuleId));
                activityController.SetNextButtonLabel("TAMAMLA");
            }
            else
            {
                ConfigureCurrentActivity();
                SetStatus(selectedModuleId + " dünyası: " + currentActivities.Count + " etkinlik.");
            }

            activityController.Begin();
            EventSystem.current?.SetSelectedGameObject(activityPanel.GetComponentInChildren<Selectable>()?.gameObject);
        }

        private void ConfigureCurrentActivity()
        {
            if (currentActivityIndex < 0 || currentActivityIndex >= currentActivities.Count) return;
            activityController.Configure(currentActivities[currentActivityIndex]);
            activityController.SetNextButtonLabel(
                currentActivityIndex == currentActivities.Count - 1 ? "ADAYI TAMAMLA" : "SONRAKİ ETKİNLİK");
        }

        private void AdvanceActivity()
        {
            if (usingStarterFallback)
            {
                CloseActivity();
                SetStatus("Örnek etkinliği tamamladın. Bu adada daha fazla içerik hazırlanıyor.");
                return;
            }

            if (currentActivityIndex + 1 < currentActivities.Count)
            {
                currentActivityIndex++;
                ConfigureCurrentActivity();
                activityController.Begin();
                if (statusLabel != null)
                    statusLabel.text = "Etkinlik " + (currentActivityIndex + 1) +
                        " / " + currentActivities.Count;
            }
            else
            {
                CloseActivity();
                SetStatus("Tebrikler! Bu adadaki tüm " + currentActivities.Count +
                    " etkinliği tamamladın. Başka bir ada keşfedebilirsin.");
                if (narrator != null) narrator.Speak("Tebrikler! Bu adadaki bütün etkinlikleri tamamladın.");
            }
        }

        public void CloseActivity()
        {
            if (activityPanel != null) activityPanel.SetActive(false);
            if (returnFocus != null) EventSystem.current?.SetSelectedGameObject(returnFocus);
            RefreshProfileSummary();
            if (statusLabel != null)
                statusLabel.text = "Başka bir ada seçebilir veya yeniden keşfedebilirsin.";
        }

        public void SetStatus(string message)
        {
            if (statusLabel != null) statusLabel.text = message;
        }

        private void RefreshProfileSummary()
        {
            ChildProfile profile = profileService.GetActiveOrCreate();
            lastProfileId = profile.profileId;
            if (profileSummaryLabel != null)
                profileSummaryLabel.text = profile.displayName + " • " + profile.age +
                    " yaş • " + profile.totalStars + " yıldız • " +
                    (profile.completedActivityIds == null ? 0 : profile.completedActivityIds.Count) + " etkinlik";
        }

        private void Update()
        {
            string activeId = PlayerPrefs.GetString("emir-ali-active-profile", "");
            if (activeId != lastProfileId) RefreshProfileSummary();
            if (activityPanel != null && activityPanel.activeSelf &&
                (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) ||
                 Input.GetKeyDown(KeyCode.JoystickButton1)))
                CloseActivity();
        }
    }
}
