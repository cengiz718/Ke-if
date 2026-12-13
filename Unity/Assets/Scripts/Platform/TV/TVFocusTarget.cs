using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EmirAli.Kesif
{
    [RequireComponent(typeof(Selectable))]
    public sealed class TVFocusTarget : MonoBehaviour, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private GameObject focusVisual;
        private Selectable selectable;

        private void Awake()
        {
            selectable = GetComponent<Selectable>();
            if (focusVisual != null) focusVisual.SetActive(false);
            if (selectable != null)
                selectable.navigation = new Navigation { mode = Navigation.Mode.Automatic };
        }

        public void OnSelect(BaseEventData eventData)
        {
            if (focusVisual != null) focusVisual.SetActive(true);
        }

        public void OnDeselect(BaseEventData eventData)
        {
            if (focusVisual != null) focusVisual.SetActive(false);
        }

        public void Select()
        {
            if (selectable != null && selectable.IsInteractable())
                EventSystem.current?.SetSelectedGameObject(gameObject);
        }
    }
}