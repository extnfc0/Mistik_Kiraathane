using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Modal panel for Falcının Küresi player choice.
    /// Shows the roll value and two buttons: "Kabul Et" and "Yeniden At".
    /// Subscribes to PlayerChoiceRequested event — no coupling to DamageResolver.
    /// </summary>
    public class FalcininKuresiPanelUI : MonoBehaviour
    {
        [Header("References")]
        public GameObject panel;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI rollValueText;
        public TextMeshProUGUI infoText;
        public Button acceptButton;
        public Button rerollButton;
        public TextMeshProUGUI acceptButtonText;
        public TextMeshProUGUI rerollButtonText;

        private System.Action<bool> _currentCallback;

        public void Initialize()
        {
            EventBus.OnPlayerChoiceRequested += OnChoiceRequested;
            EventBus.OnRunStarted += () => { if (panel != null) panel.SetActive(false); };

            if (acceptButton != null)
                acceptButton.onClick.AddListener(() => Respond(true));
            if (rerollButton != null)
                rerollButton.onClick.AddListener(() => Respond(false));

            if (panel != null)
                panel.SetActive(false);
        }

        private void OnChoiceRequested(PlayerChoiceRequest request)
        {
            _currentCallback = request.callback;

            if (panel != null) panel.SetActive(true);

            SetText(titleText, "Falcının Küresi");
            SetText(rollValueText, $"{request.rollValue}");
            SetText(infoText, $"{request.diceName} — Atış sonucu: {request.rollValue}/{request.effectiveMax}\nKabul mü, yeniden mi?");
            SetText(acceptButtonText, "Kabul Et");
            SetText(rerollButtonText, "Yeniden At");
        }

        private void Respond(bool accepted)
        {
            if (panel != null) panel.SetActive(false);

            _currentCallback?.Invoke(accepted);
            _currentCallback = null;

            EventBus.FirePlayerChoiceResolved(accepted);
        }

        private void SetText(TextMeshProUGUI tmp, string text)
        {
            if (tmp != null) tmp.text = text;
        }
    }
}
