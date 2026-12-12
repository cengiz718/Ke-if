using UnityEngine;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    public sealed class DiscoveryWorldController : MonoBehaviour
    {
        [SerializeField] private Text statusLabel;
        [SerializeField] private Text selectedWorldLabel;

        public void SelectIsland(string islandId, string displayName)
        {
            if (selectedWorldLabel != null)
                selectedWorldLabel.text = displayName;

            if (statusLabel != null)
                statusLabel.text = displayName + " adası seçildi. Keşfe hazır!";
        }

        public void SetStatus(string message)
        {
            if (statusLabel != null) statusLabel.text = message;
        }
    }
}
