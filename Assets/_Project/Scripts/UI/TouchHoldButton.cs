using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DesiRacer.UI
{
    public class TouchHoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public Action<bool> onStateChanged;

        public void OnPointerDown(PointerEventData eventData)
        {
            onStateChanged?.Invoke(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            onStateChanged?.Invoke(false);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            onStateChanged?.Invoke(false);
        }

        // HUD gets deactivated on crash/pause while a finger is still down -> no PointerUp is ever delivered.
        // Release the input here so brake/nitro/steer never stay stuck after revive or restart.
        private void OnDisable()
        {
            onStateChanged?.Invoke(false);
        }
    }
}
