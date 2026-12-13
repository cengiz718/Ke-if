using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections;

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
        [SerializeField] private string gameType = "multiple-choice";
        [SerializeField] private float memoryPreviewSeconds = 3f;
        private bool memoryCovered;
        private Coroutine memoryRoutine;

        [Header("UI")]
        [SerializeField] private Text titleLabel;
        [SerializeField] private Text instructionLabel;
        [SerializeField] private Text feedbackLabel;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private Text[] choiceLabels;
        [SerializeField] private Button hintButton;
        [SerializeField] private Button repeatButton;
        [SerializeField] private Button nextButton;

        [Header("Offline services")]
        [SerializeField] private OfflineNarrator narrator;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip positiveFeedback;

        private bool completed;
        private ChildProfile activeProfile;
        private readonly ChildProfileService profileService = new ChildProfileService();

        public event Action NextRequested;

        private void Start()
        {
            activeProfile = profileService.GetActiveOrCreate();
            if (hintButton != null) hintButton.onClick.AddListener(ShowHint);
            if (repeatButton != null) repeatButton.onClick.AddListener(ReplayInstruction);
            if (nextButton != null) nextButton.onClick.AddListener(RequestNext);
            Render();
        }

        private void OnDestroy()
        {
            if (memoryRoutine != null) StopCoroutine(memoryRoutine);
            if (hintButton != null) hintButton.onClick.RemoveListener(ShowHint);
            if (repeatButton != null) repeatButton.onClick.RemoveListener(ReplayInstruction);
            if (nextButton != null) nextButton.onClick.RemoveListener(RequestNext);
        }

        public void Configure(ActivityDefinition data)
        {
            if (memoryRoutine != null) { StopCoroutine(memoryRoutine); memoryRoutine = null; }
            if (data == null || !data.IsPlayableOffline()) return;
            activityId = data.id;
            gameType = string.IsNullOrWhiteSpace(data.gameType) ? "multiple-choice" : data.gameType;
            activityTitle = data.title;
            instruction = data.prompt;
            hint = data.hint;
            choices = (string[])data.choices.Clone();
            correctChoiceIndex = data.correctChoiceIndex;
            rewardStars = Mathf.Clamp(data.difficulty, 1, 3);
            completed = false;
            memoryCovered = false;
            Render();
        }

        public void Configure(StarterActivityData data)
        {
            if (memoryRoutine != null) { StopCoroutine(memoryRoutine); memoryRoutine = null; }
            if (data == null) return;
            activityId = data.id;
            gameType = "multiple-choice";
            activityTitle = data.title;
            instruction = data.instruction;
            hint = data.hint;
            choices = data.choices == null ? new string[0] : (string[])data.choices.Clone();
            correctChoiceIndex = Mathf.Clamp(data.correctIndex, 0, Mathf.Max(0, choices.Length - 1));
            rewardStars = Mathf.Clamp(data.stars, 1, 3);
            completed = false;
            memoryCovered = false;
            Render();
        }

        public void Begin()
        {
            completed = false;
            activeProfile = profileService.GetActiveOrCreate();
            Render();
            FocusFirstChoice();
            ReplayInstruction();
            if (memoryRoutine != null) StopCoroutine(memoryRoutine);
            memoryRoutine = gameType == "memory" ? StartCoroutine(MemoryPreview()) : null;
        }

        private void FocusFirstChoice()
        {
            if (choiceButtons == null) return;
            foreach (Button button in choiceButtons)
            {
                if (button == null || !button.interactable) continue;
                EventSystem.current?.SetSelectedGameObject(button.gameObject);
                return;
            }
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
                choiceButtons[i].interactable = i < choices.Length && gameType != "memory";
                choiceButtons[i].onClick.AddListener(() => Choose(index));
            }
            if (nextButton != null) nextButton.interactable = false;
        }


        private IEnumerator MemoryPreview()
        {
            memoryCovered = false;
            if (feedbackLabel != null)
                feedbackLabel.text = "Kartlara dikkatlice bak! Birazdan üzerleri kapanacak.";
            if (narrator != null) narrator.Speak("Kartlara dikkatlice bak. Yerlerini aklında tut.");
            if (choiceButtons != null)
                foreach (Button button in choiceButtons)
                    if (button != null) button.interactable = false;

            yield return new WaitForSeconds(Mathf.Clamp(memoryPreviewSeconds, 1.5f, 8f));

            if (completed) yield break;
            memoryCovered = true;
            if (choiceLabels != null)
                for (int i = 0; i < choiceLabels.Length; i++)
                    if (choiceLabels[i] != null && choiceButtons != null &&
                        i < choiceButtons.Length && choiceButtons[i] != null &&
                        i < choices.Length)
                        choiceLabels[i].text = "❔";
            if (choiceButtons != null)
                for (int i = 0; i < choiceButtons.Length; i++)
                    if (choiceButtons[i] != null)
                        choiceButtons[i].interactable = i < choices.Length;
            if (feedbackLabel != null) feedbackLabel.text = "Şimdi hatırladığın doğru kartı seç!";
            FocusFirstChoice();
        }

        private void RevealMemoryCards()
        {
            if (gameType != "memory" || !memoryCovered || choiceLabels == null) return;
            for (int i = 0; i < choiceLabels.Length && i < choices.Length; i++)
                if (choiceLabels[i] != null) choiceLabels[i].text = choices[i];
            memoryCovered = false;
        }

        public void ReplayInstruction()
        {
            if (audioSource != null && audioSource.isPlaying) audioSource.Stop();
            if (narrator != null)
            {
                narrator.Stop();
                narrator.Speak(instruction);
            }
            else if (feedbackLabel != null) feedbackLabel.text = instruction;
        }

        public void ShowHint()
        {
            string message = string.IsNullOrWhiteSpace(hint)
                ? "Bir kez daha düşün ve seçenekleri dikkatle incele."
                : hint;
            if (feedbackLabel != null) feedbackLabel.text = message;
            if (narrator != null) narrator.Speak(message);
        }

        public void Choose(int index)
        {
            if (completed || index < 0 || choices == null || index >= choices.Length) return;
            if (index == correctChoiceIndex)
            {
                RevealMemoryCards();
                completed = true;
                if (activeProfile == null) activeProfile = profileService.GetActiveOrCreate();
                bool alreadyCompleted = activeProfile.completedActivityIds != null &&
                    activeProfile.completedActivityIds.Contains(activityId);
                activeProfile.RecordCompletion(activityId, rewardStars);
                bool saved = profileService.Save(activeProfile);
                string successMessage = !saved
                    ? "Doğru cevap! Ancak ilerleme kaydedilemedi. Bir yetişkine haber ver."
                    : alreadyCompleted
                        ? "Harika tekrar! Bu etkinliği daha önce tamamlamıştın."
                        : "Harika! Doğru cevabı buldun. " + rewardStars + " yıldız kazandın!";
                if (feedbackLabel != null) feedbackLabel.text = successMessage;
                if (narrator != null) narrator.Speak(successMessage);
                if (audioSource != null && positiveFeedback != null) audioSource.PlayOneShot(positiveFeedback);
                if (choiceButtons != null)
                    foreach (var button in choiceButtons)
                        if (button != null) button.interactable = false;
                if (nextButton != null)
                {
                    nextButton.interactable = true;
                    EventSystem.current?.SetSelectedGameObject(nextButton.gameObject);
                }
            }
            else
            {
                if (feedbackLabel != null) feedbackLabel.text = gameType == "memory"
                    ? "Güzel deneme. Kartların yerini hatırlamaya çalış ve tekrar dene."
                    : "Güzel deneme. İpucunu kullanıp tekrar deneyebilirsin.";
                if (narrator != null) narrator.Speak("Güzel deneme. Tekrar deneyebilirsin.");
            }
        }

        public void SetNextButtonLabel(string label)
        {
            if (nextButton == null) return;
            Text text = nextButton.GetComponentInChildren<Text>();
            if (text != null) text.text = label;
        }

        private void RequestNext()
        {
            if (completed) NextRequested?.Invoke();
        }
    }
}
