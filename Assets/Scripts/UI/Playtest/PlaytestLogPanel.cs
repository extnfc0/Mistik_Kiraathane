using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    internal class PlaytestLogPanel
    {
        private readonly int _maxLines;
        private TextMeshProUGUI _logText;
        private readonly List<string> _logLines = new List<string>();

        internal PlaytestLogPanel(int maxLines = 30)
        {
            _maxLines = maxLines;
        }

        internal void Build(Transform parent)
        {
            // Fill whatever parent region is provided
            var logSection = PlaytestUIHelpers.CreateRegion("LogSection", parent,
                new Vector2(0f, 0f), new Vector2(1f, 1f),
                new Vector2(2f, 2f), new Vector2(-2f, 0f),
                new Color(0f, 0f, 0f, 0f));

            PlaytestUIHelpers.CreateText("LogTitle", logSection.transform,
                "■ LOG", PlaytestUIStyles.FontTitle, Color.yellow)
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(2f, -30f), new Vector2(-2f, 0f));

            _logText = BuildLogScroll(logSection.transform);
        }

        internal void AppendLog(string msg)
        {
            _logLines.Add(msg);
            if (_logLines.Count > _maxLines) _logLines.RemoveAt(0);
            if (_logText != null)
                _logText.text = string.Join("\n", _logLines);
        }

        private TextMeshProUGUI BuildLogScroll(Transform parent)
        {
            var srGo = new GameObject("LogScroll");
            srGo.transform.SetParent(parent, false);
            var srRT = srGo.AddComponent<RectTransform>();
            srRT.anchorMin = new Vector2(0f, 0f);
            srRT.anchorMax = new Vector2(1f, 1f);
            srRT.offsetMin = new Vector2(2f, 2f);
            srRT.offsetMax = new Vector2(-2f, -34f);
            var sr = srGo.AddComponent<ScrollRect>();
            sr.horizontal        = false;
            sr.vertical          = true;
            sr.scrollSensitivity = 40f;

            var vpGo = new GameObject("VP");
            vpGo.transform.SetParent(srGo.transform, false);
            vpGo.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            vpGo.AddComponent<Mask>().showMaskGraphic = false;
            var vpRT = vpGo.GetComponent<RectTransform>();
            vpRT.anchorMin = Vector2.zero;
            vpRT.anchorMax = Vector2.one;
            vpRT.offsetMin = Vector2.zero;
            vpRT.offsetMax = Vector2.zero;
            sr.viewport = vpRT;

            var contentGo = new GameObject("LogContent");
            contentGo.transform.SetParent(vpGo.transform, false);
            var contentRT = contentGo.AddComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0f, 1f);
            contentRT.anchorMax = new Vector2(1f, 1f);
            contentRT.pivot     = new Vector2(0.5f, 1f);
            contentRT.offsetMin = Vector2.zero;
            contentRT.offsetMax = Vector2.zero;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = contentRT;

            var t = contentGo.AddComponent<TextMeshProUGUI>();
            t.text          = "(log boş)";
            t.fontSize      = PlaytestUIStyles.FontMicro;
            t.color         = new Color(0.8f, 0.8f, 0.8f);
            t.raycastTarget = false;
            return t;
        }
    }
}
