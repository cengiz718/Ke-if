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
        private readonly ChildProfileService profileService = new ChildProfileService();

        private void Start()
        {
            var loader = new ContentCatalogLoader();
            var modules = loader.LoadModules();
            int drafts = 0;
            if (modules != null && modules.modules != null)
            {
                foreach (var module in modules.modules)
                {
                    ActivityFile file = loader.LoadModule(module.id);
                    if (file != null && file.activities != null) drafts += file.activities.Count;
                }
            }
            int moduleCount = modules != null && modules.modules != null ? modules.modules.Count : 0;
            RefreshProfileSummary();
            if (statusLabel != null)
                statusLabel.text = moduleCount + " eğitim dünyası hazır. " + drafts +
                    " içerik taslağı ve 20 oynanabilir örnek mini etkinlik bulunuyor.";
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
            returnFocus = EventSystem.current == null ? null : EventSystem.current.currentSelectedGameObject;
            activityPanel.SetActive(true);
            activityController.Configure(StarterActivityCatalog.Get(selectedModuleId));
            activityController.Begin();
            EventSystem.current?.SetSelectedGameObject(activityPanel.GetComponentInChildren<Selectable>()?.gameObject);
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
                (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) || Input.GetKeyDown(KeyCode.JoystickButton1)))
                CloseActivity();
        }
    }
}