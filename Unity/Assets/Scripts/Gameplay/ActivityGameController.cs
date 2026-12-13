using UnityEngine;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    public sealed class ActivityGameController : MonoBehaviour
    {
        [Header("Activity")]
        [SerializeField] private string activityTitle = "Birlikte öğrenelim";
        [TextArea, SerializeField] private string instruction;
        [SerializeField] private string[] choices = { "A", "B", "C" };
        [SerializeField] private int correctChoiceIndex;
        [SerializeField] private int rewardStars = 1;

        [Header("UI")]
        [SerializeField] private Text titleLabel;
        [SerializeField] private Text instructionLabel;
        [SerializeField] private Text feedbackLabel;
        [SerializeField] private Button[] choiceButtons;
        [SerializeField] private Text[] choiceLabels;

        [Header("Offline audio")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip recordedInstruction;
        [SerializeField] private AudioClip positiveFeedback;

        [Header("Local progress")]
        [SerializeField] private string activityId = "sample-activity";
        [SerializeField] private string profileId = "default";
        private bool completed;
        private ChildProfile activeProfile;
        private readonly LocalProgressStore progressStore = new LocalProgressStore();

        private void Start()
        {
            activeProfile = progressStore.Load(profileId);
            if (activeProfile == null)
                activeProfile = new ChildProfile { profileId = profileId, displayName = "Kaşif" };
            if (choices == null) choices = new string[0];
            if (choiceButtons == null) choiceButtons = new Button[0];
            if (titleLabel != null) titleLabel.text = activityTitle;
            if (instructionLabel != null) instructionLabel.text = instruction;
            if (feedbackLabel != null) feedbackLabel.text = "Hazırsan başlayalım!";
            for (int i = 0; i < choiceButtons.Length; i++)
            {
                int index = i;
                if (choiceLabels != null && i < choiceLabels.Length && choiceLabels[i] != null)
                    choiceLabels[i].text = i < choices.Length ? choices[i] : "";
                if (choiceButtons[i] != null)
                {
                    choiceButtons[i].interactable = i < choices.Length;
                    choiceButtons[i].onClick.AddListener(() => Choose(index));
                }
            }
            ReplayInstruction();
        }

        public void ReplayInstruction()
        {
            if (audioSource != null && recordedInstruction != null)
            {
                audioSource.Stop();
                audioSource.clip = recordedInstruction;
                audioSource.Play();
            }
            else if (feedbackLabel != null)
            {
                feedbackLabel.text = "Ses kaydı bulunamadı. Yönergeyi ekrandan okuyabilirsin.";
            }
        }

        public void Choose(int index)
        {
            if (completed || index < 0 || index >= choices.Length) return;
            if (index == correctChoiceIndex)
            {
                completed = true;
                activeProfile.RecordCompletion(activityId, rewardStars);
                if (!progressStore.Save(activeProfile))
                    Debug.LogWarning("İlerleme kaydedilemedi; etkinlik tamamlandı ancak yerel kayıt başarısız.");
                if (feedbackLabel != null) feedbackLabel.text = "Harika! Doğru cevabı buldun!";
                if (audioSource != null && positiveFeedback != null)
                    audioSource.PlayOneShot(positiveFeedback);
                if (choiceButtons != null)
                    foreach (var button in choiceButtons)
                        if (button != null) button.interactable = false;
            }
            else if (feedbackLabel != null)
            {
                feedbackLabel.text = "Güzel deneme. Bir ipucu alıp tekrar deneyebilirsin.";
            }
        }
    }
}
