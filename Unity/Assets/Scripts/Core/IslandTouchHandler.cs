using UnityEngine;
using UnityEngine.EventSystems;

namespace EmirAli.Kesif
{
    // Makes the visible 3D island itself selectable by touch, mouse, and TV pointer.
    public sealed class IslandTouchHandler : MonoBehaviour, IPointerClickHandler
    {
        private DiscoveryWorldController controller;
        private string islandId;
        private string displayName;

        public void Configure(DiscoveryWorldController owner, string id, string label)
        {
            controller = owner;
            islandId = id;
            displayName = label;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller != null)
                controller.SelectIsland(islandId, displayName);
        }
    }
}