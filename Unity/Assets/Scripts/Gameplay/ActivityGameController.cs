using UnityEngine;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    public sealed class ActivityGameController : MonoBehaviour
    {
        [Header("Activity")]
        [SerializeField] private string activityId = "starter-animals";
        [SerializeField] private string activityTitle = "Birlikte öğrenelim";
        [TextArea, SerializeField] private string instruction;
        [TextArea, SerializeField] private string hint;
        [SerializeField] private string[] choices = { "A", "B", "C" };
        [SerializeField] private int correctChoiceIndex;
        [SerializeField] private int rewardStars = 1;

        [Header("UI")]
        [SerializeField] private Text titleLabel;
        [SerializeField] private Text instructionLabel;
        [SerializeField] private Text feedbackLabel;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private Text[] choiceLabels;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button repeatButton;

        [Header("Offline services")]
        [SerializeField] private OfflineNarrator narrator;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip positiveFeedback;

        private bool completed;
        private ChildProfile activeProfile;
        private readonly LocalProgressStore progressStore = new LocalProgressStore();

        private void Start()
        {
            activeProfile = progressStore.Load("default");
            if (activeProfile == null)
                activeProfile = new ChildProfile { profileId = "default", displayName = "Kaşif" };

            if (hintButton != null) hintButton.onClick.AddListener(ShowHint);
            if (repeatButton != null) repeatButton.onClick.AddListener(ReplayInstruction);
            Render();
        }

        public void Configure(StarterActivityData data)
        {
            if (data == null) return;
            activityId = data.id;
            activityTitle = data.title;
            instruction = data.instruction;
            hint = data.hint;
            choices = data.choices == null ? new string[0] : (string[])data.choices.Clone();
            correctChoiceIndex = Mathf.Clamp(data.correctIndex, 0, Mathf.Max(0, choices.Length - 1));
            rewardStars = Mathf.Clamp(data.stars, 1, 3);
            completed = false;
            Render();
        }

        public void Begin()
        {
            completed = false;
            if (activeProfile == null)
            {
                activeProfile = progressStore.Load("default");
                if (activeProfile == null)
                    activeProfile = new ChildProfile { profileId = "default", displayName = "Kaşif" };
            }
            Render();
            ReplayInstruction();
        }

        private void Render()
        {
            if (titleLabel != null) titleLabel.text = activityTitle;
            if (instructionLabel != null) instructionLabel.text = instruction;
            if (feedbackLabel != null) feedbackLabel.text = "Hazırsan doğru cevabı bul!";
            if (choiceButtons == null) choiceButtons = new Button[0];
            if (choices == null) choices = new string[0];
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                int index = i;
                if (choiceLabels != null && i < choiceLabels.Length && choiceLabels[i] != null)
                    choiceLabels[i].text = i < choices.Length ? choices[i] : "";
                if (choiceButtons[i] == null) continue;
                choiceButtons[i].onClick.RemoveAllListeners();
                choiceButtons[i].interactable = i < choices.Length;
                choiceButtons[i].onClick.AddListener(() => Choose(index));
            }
        }

        public void ReplayInstruction()
        {
            if (narrator != null) narrator.Speak(instruction);
            else if (feedbackLabel != null) feedbackLabel.text = instruction;
            if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
        }

        public void ShowHint()
        {
            if (feedbackLabel != null)
                feedbackLabel.text = string.IsNullOrWhiteSpace(hint)
                    ? "Bir kez daha düşün ve seçenekleri dikkatle incele."
                    : hint;
            if (narrator != null) narrator.Speak(hint);
        }

        public void Choose(int index)
        {
            if (completed || index < 0 || choices == null || index >= choices.Length) return;
            if (index == correctChoiceIndex)
            {
                completed = true;
                if (activeProfile == null)
                    activeProfile = new ChildProfile { profileId = "default", displayName = "Kaşif" };
                activeProfile.RecordCompletion(activityId, rewardStars);
                if (!progressStore.Save(activeProfile))
                    Debug.LogWarning("İlerleme kaydedilemedi; etkinlik tamamlandı ancak yerel kayıt başarısız.");
                if (feedbackLabel != null) feedbackLabel.text = "Harika! Doğru cevabı buldun. Bir yıldız kazandın!";
                if (narrator != null) narrator.Speak("Harika! Doğru cevabı buldun.");
                if (audioSource != null && positiveFeedback != null)
                    audioSource.PlayOneShot(positiveFeedback);
                if (choiceButtons != null)
                    foreach (var button in choiceButtons)
                        if (button != null) button.interactable = false;
            }
            else
            {
                if (feedbackLabel != null) feedbackLabel.text = "Güzel deneme. İpucunu kullanıp tekrar deneyebilirsin.";
                if (narrator != null) narrator.Speak("Güzel deneme. Tekrar deneyebilirsin.");
            }
        }
    }
}