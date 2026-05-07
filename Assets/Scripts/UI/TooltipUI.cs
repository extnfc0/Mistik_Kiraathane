using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Simple tooltip panel that shows on hover/click for buff details.
    /// </summary>
    public class TooltipUI : MonoBehaviour
    {
        [Header("References")]
        public GameObject tooltipPanel;
        public TextMeshProUGUI tooltipText;

        private static TooltipUI _instance;

        private void Awake()
        {
            _instance = this;
            Hide();
        }

        public static void Show(string text, Vector3 position)
        {
            if (_instance == null) return;
            if (_instance.tooltipPanel != null)
            {
                _instance.tooltipPanel.SetActive(true);
                _instance.tooltipPanel.transform.position = position;
            }
            if (_instance.tooltipText != null)
                _instance.tooltipText.text = text;
        }

        public static void Hide()
        {
            if (_instance == null) return;
            if (_instance.tooltipPanel != null)
                _instance.tooltipPanel.SetActive(false);
        }
    }
}
