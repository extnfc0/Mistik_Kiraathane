using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    /// <summary>
    /// Scrollable combat log panel. Shows all log messages.
    /// Newest at the bottom. Keeps at least 200 lines.
    /// </summary>
    public class LogPanelUI : MonoBehaviour
    {
        [Header("References")]
        public TextMeshProUGUI logText;
        public ScrollRect scrollRect;
        public Button clearButton;

        private UnityEngine.UI.Text _fallbackLogText;

        private List<string> _logLines = new List<string>();
        private int _maxLines = GameConstants.MaxLogLines;

        public void Initialize()
        {
            EnsureProgrammaticUI();

            EventBus.OnLogMessage += AddLogLine;

            if (clearButton != null)
                clearButton.onClick.AddListener(ClearLog);

            ClearLog();
        }

        private void EnsureProgrammaticUI()
        {
            if (logText != null && scrollRect != null && scrollRect.content != null) return;

            var bg = gameObject.GetComponent<Image>();
            if (bg == null)
            {
                bg = gameObject.AddComponent<Image>();
                bg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
            }

            var scrollGo = transform.Find("ScrollRect")?.gameObject;
            if (scrollGo == null)
            {
                scrollGo = new GameObject("ScrollRect");
                scrollGo.transform.SetParent(this.transform, false);
            }
            scrollRect = scrollGo.GetComponent<ScrollRect>();
            if (scrollRect == null) scrollRect = scrollGo.AddComponent<ScrollRect>();
            
            var scrollTransform = GetOrAddRectTransform(scrollGo);
            scrollTransform.anchorMin = Vector2.zero;
            scrollTransform.anchorMax = Vector2.one;
            scrollTransform.sizeDelta = Vector2.zero;

            var viewportGo = scrollGo.transform.Find("Viewport")?.gameObject;
            if (viewportGo == null)
            {
                viewportGo = new GameObject("Viewport");
                viewportGo.transform.SetParent(scrollGo.transform, false);
            }
            if (viewportGo.GetComponent<Image>() == null)
            {
                var vBg = viewportGo.AddComponent<Image>();
                vBg.color = new Color(0, 0, 0, 0); // transparent background for mask
            }
            if (viewportGo.GetComponent<RectMask2D>() == null) viewportGo.AddComponent<RectMask2D>();
            var viewportTransform = GetOrAddRectTransform(viewportGo);
            viewportTransform.anchorMin = Vector2.zero;
            viewportTransform.anchorMax = Vector2.one;
            viewportTransform.sizeDelta = Vector2.zero;

            var contentGo = viewportGo.transform.Find("Content")?.gameObject;
            if (contentGo == null)
            {
                contentGo = new GameObject("Content");
                contentGo.transform.SetParent(viewportGo.transform, false);
            }
            var contentTransform = GetOrAddRectTransform(contentGo);
            contentTransform.anchorMin = new Vector2(0, 1);
            contentTransform.anchorMax = new Vector2(1, 1);
            contentTransform.pivot = new Vector2(0.5f, 1);
            contentTransform.sizeDelta = new Vector2(0, 0);
            
            var contentLayout = contentGo.GetComponent<VerticalLayoutGroup>();
            if (contentLayout == null)
            {
                contentLayout = contentGo.AddComponent<VerticalLayoutGroup>();
                contentLayout.childControlHeight = true;
                contentLayout.childControlWidth = true;
                contentLayout.childForceExpandHeight = false;
            }

            var txtGo = contentGo.transform.Find("LogText")?.gameObject;
            if (txtGo == null)
            {
                txtGo = new GameObject("LogText");
                txtGo.transform.SetParent(contentGo.transform, false);
            }
            logText = txtGo.GetComponent<TextMeshProUGUI>();
            _fallbackLogText = txtGo.GetComponent<UnityEngine.UI.Text>();

            if (logText == null && _fallbackLogText == null)
            {
                // Check if TMP is imported to avoid Editor popup during Play Mode
                if (Resources.Load("TMP Settings") != null)
                {
                    logText = txtGo.AddComponent<TextMeshProUGUI>();
                    logText.fontSize = 14;
                    logText.color = Color.white;
                    logText.alignment = TextAlignmentOptions.TopLeft;
                }
                else
                {
                    Debug.LogWarning("TMP Essential Resources missing. Import them via Window > TextMeshPro > Import TMP Essential Resources, or fallback Text will be used.");
                    _fallbackLogText = txtGo.AddComponent<UnityEngine.UI.Text>();
                    _fallbackLogText.fontSize = 14;
                    _fallbackLogText.color = Color.white;
                    _fallbackLogText.alignment = TextAnchor.UpperLeft;
                    // Note: standard Text requires a font, Arial is default but sometimes needs explicit load
                    _fallbackLogText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
            }

            var contentFitter = contentGo.GetComponent<ContentSizeFitter>();
            if (contentFitter == null)
            {
                contentFitter = contentGo.AddComponent<ContentSizeFitter>();
                contentFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            }

            scrollRect.content = contentTransform;
            scrollRect.viewport = viewportTransform;
            scrollRect.vertical = true;
            scrollRect.horizontal = false;

            var layoutElem = gameObject.GetComponent<LayoutElement>();
            if (layoutElem == null)
            {
                layoutElem = gameObject.AddComponent<LayoutElement>();
                layoutElem.minHeight = 200;
                layoutElem.preferredHeight = 300;
            }
        }

        private RectTransform GetOrAddRectTransform(GameObject go)
        {
            var rect = go.GetComponent<RectTransform>();
            if (rect == null)
                rect = go.AddComponent<RectTransform>();
            return rect;
        }


        private void AddLogLine(string msg)
        {
            _logLines.Add(msg);

            // Trim if exceeding max
            while (_logLines.Count > _maxLines)
            {
                _logLines.RemoveAt(0);
            }

            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (logText == null && _fallbackLogText == null) return;

            string joined = string.Join("\n", _logLines);
            if (logText != null) logText.text = joined;
            if (_fallbackLogText != null) _fallbackLogText.text = joined;

            // Auto-scroll to bottom
            if (scrollRect != null)
            {
                Canvas.ForceUpdateCanvases();
                scrollRect.verticalNormalizedPosition = 0f;
            }
        }

        private void ClearLog()
        {
            _logLines.Clear();
            if (logText != null) logText.text = "";
            if (_fallbackLogText != null) _fallbackLogText.text = "";
        }
    }
}
