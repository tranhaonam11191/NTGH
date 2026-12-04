using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace NTGH.UI
{
    /// <summary>
    /// Passes clicks on the card reward screen's focus backdrop, with the pointer data, to
    /// <see cref="TeammateCardRewardController"/> so it can tell which face-down card was under the finger.
    /// Added at runtime; no prefab holds it.
    /// </summary>
    [DisallowMultipleComponent]
    public class CardRevealTapCatcher : MonoBehaviour, IPointerClickHandler
    {
        public Action<PointerEventData> Clicked;

        public void OnPointerClick(PointerEventData eventData)
        {
            Clicked?.Invoke(eventData);
        }
    }
}
