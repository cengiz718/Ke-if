using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    public sealed class ParentAreaController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private InputField pinInput;
        [SerializeField] private Button pinSubmitButton;
        [SerializeField] private Text statusLabel;
        [SerializeField] private GameObject parentContent;
        [SerializeField] private InputField childNameInput;
        [SerializeField] private InputField childAgeInput;
        [SerializeField] private Text profileListLabel;

        private readonly ParentPinService pinService = new ParentPinService();
        private readonly ChildProfileService profileService = new ChildProfileService();
        private int failedAttempts;
        private float lockedUntil;
        private int selectedProfileIndex;
        private GameObject returnFocus;

        public void Open()
        {
            returnFocus = UnityEngine.EventSystems.EventSystem.current == null ? null :
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject;
            if (panel != null) panel.SetActive(true);
            if (parentContent != null) parentContent.SetActive(false);
            if (pinInput != null) { pinInput.text = ""; pinInput.gameObject.SetActive(true); }
            if (pinSubmitButton != null) pinSubmitButton.gameObject.SetActive(true);
            if (statusLabel != null)
                statusLabel.text = pinService.IsConfigured()
                    ? "Ebeveyn alanı için PIN kodunu gir."
                    : "İlk kullanım: 4-8 rakamlı bir ebeveyn PIN'i oluştur.";
            RefreshProfiles();
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(pinInput == null ? null : pinInput.gameObject);
        }

        public void Submit()
        {
            if (Time.unscaledTime < lockedUntil)
            {
                if (statusLabel != null) statusLabel.text = "Çok fazla deneme yapıldı. Biraz bekle.";
                return;
            }
            string pin = pinInput == null ? "" : pinInput.text;
            if (!pinService.IsConfigured())
            {
                if (!pinService.SetPin(pin))
                {
                    if (statusLabel != null) statusLabel.text = "PIN 4-8 rakamdan oluşmalıdır.";
                    return;
                }
                failedAttempts = 0;
                Unlock();
                if (statusLabel != null) statusLabel.text = "PIN oluşturuldu. Ebeveyn alanı açıldı.";
                return;
            }
            if (pinService.Verify(pin))
            {
                failedAttempts = 0;
                Unlock();
                if (statusLabel != null) statusLabel.text = "Ebeveyn alanı açıldı.";
            }
            else
            {
                failedAttempts++;
                if (failedAttempts >= 5)
                {
                    failedAttempts = 0;
                    lockedUntil = Time.unscaledTime + 30f;
                    if (statusLabel != null) statusLabel.text = "5 hatalı deneme. 30 saniye bekle.";
                }
                else if (statusLabel != null)
                    statusLabel.text = "PIN doğru değil. Tekrar deneyebilirsin.";
            }
            if (pinInput != null) pinInput.text = "";
        }

        public void CreateChildProfile()
        {
            string displayName = childNameInput == null ? "" : childNameInput.text;
            int age;
            if (childAgeInput == null || !int.TryParse(childAgeInput.text, out age) || age < 3 || age > 7)
            {
                if (statusLabel != null) statusLabel.text = "Yaş 3 ile 7 arasında olmalıdır.";
                return;
            }
            ChildProfile created;
            if (!profileService.Create(displayName, age, out created))
            {
                if (statusLabel != null) statusLabel.text = "Profil oluşturulamadı. İsim gir ve en fazla 8 profil kullan.";
                return;
            }
            if (childNameInput != null) childNameInput.text = "";
            if (childAgeInput != null) childAgeInput.text = "";
            if (statusLabel != null) statusLabel.text = created.displayName + " profili oluşturuldu ve etkinleştirildi.";
            RefreshProfiles();
        }

        public void SwitchProfile()
        {
            var profiles = profileService.GetAll();
            if (profiles.Count == 0) return;
            selectedProfileIndex = (selectedProfileIndex + 1) % profiles.Count;
            profileService.SetActive(profiles[selectedProfileIndex].profileId);
            if (statusLabel != null)
                statusLabel.text = "Aktif çocuk profili: " + profiles[selectedProfileIndex].displayName;
            RefreshProfiles();
        }

        private void RefreshProfiles()
        {
            if (profileListLabel == null) return;
            var profiles = profileService.GetAll();
            string activeId = PlayerPrefs.GetString("emir-ali-active-profile", "");
            var builder = new StringBuilder("ÇOCUK PROFİLLERİ\n");
            for (int i = 0; i < profiles.Count; i++)
            {
                ChildProfile profile = profiles[i];
                builder.Append(profile.profileId == activeId ? "★ " : "• ");
                builder.Append(profile.displayName).Append(" (").Append(profile.age)
                    .Append(" yaş) - ").Append(profile.totalStars).Append(" yıldız\n");
                if (profile.profileId == activeId) selectedProfileIndex = i;
            }
            if (profiles.Count == 0) builder.Append("Henüz profil oluşturulmadı.");
            profileListLabel.text = builder.ToString();
        }

        private void Unlock()
        {
            if (parentContent != null) parentContent.SetActive(true);
            if (pinInput != null) pinInput.gameObject.SetActive(false);
            if (pinSubmitButton != null) pinSubmitButton.gameObject.SetActive(false);
            RefreshProfiles();
            UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(
                childNameInput == null ? null : childNameInput.gameObject);
        }

        public void Close()
        {
            if (panel != null) panel.SetActive(false);
            if (parentContent != null) parentContent.SetActive(false);
            if (returnFocus != null)
                UnityEngine.EventSystems.EventSystem.current?.SetSelectedGameObject(returnFocus);
        }

        private void Update()
        {
            if (panel != null && panel.activeSelf &&
                (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Backspace) ||
                 Input.GetKeyDown(KeyCode.JoystickButton1)))
                Close();
        }
    }
}