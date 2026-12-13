using UnityEngine;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    public sealed class ParentAreaController : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private InputField pinInput;
        [SerializeField] private Text statusLabel;
        [SerializeField] private GameObject parentContent;
        private readonly ParentPinService pinService = new ParentPinService();
        private int failedAttempts;
        private float lockedUntil;

        public void Open()
        {
            if (panel != null) panel.SetActive(true);
            if (parentContent != null) parentContent.SetActive(false);
            if (pinInput != null) pinInput.text = "";
            if (statusLabel != null)
                statusLabel.text = pinService.IsConfigured()
                    ? "Ebeveyn alanı için PIN kodunu gir."
                    : "İlk kullanım: 4-8 rakamlı bir ebeveyn PIN'i oluştur.";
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

        private void Unlock()
        {
            if (parentContent != null) parentContent.SetActive(true);
        }

        public void Close()
        {
            if (panel != null) panel.SetActive(false);
            if (parentContent != null) parentContent.SetActive(false);
        }
    }
}