using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    internal static class PlaytestUIHelpers
    {
        internal static GameObject CreateRegion(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return go;
        }

        internal static TextMeshProUGUI CreateText(string name, Transform parent,
            string text, float fontSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text          = text;
            t.fontSize      = fontSize;
            t.color         = color;
            t.raycastTarget = false;
            t.overflowMode  = TextOverflowModes.Ellipsis;
            return t;
        }

        internal static Button CreateButton(string name, Transform parent,
            string label, Action onClick, Color bg)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontNormal);
            return btn;
        }

        internal static Transform CreateScrollArea(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var srGo = new GameObject(name);
            srGo.transform.SetParent(parent, false);
            var srRT = srGo.AddComponent<RectTransform>();
            srRT.anchorMin = anchorMin;
            srRT.anchorMax = anchorMax;
            srRT.offsetMin = offsetMin;
            srRT.offsetMax = offsetMax;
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

            var contentGo = new GameObject("Content");
            contentGo.transform.SetParent(vpGo.transform, false);
            var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
            vlg.spacing              = 3f;
            vlg.padding              = new RectOffset(3, 3, 3, 3);
            vlg.childControlWidth    = true;
            vlg.childControlHeight   = true;
            vlg.childForceExpandWidth  = true;
            vlg.childForceExpandHeight = false;
            var contentRT = contentGo.GetComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0f, 1f);
            contentRT.anchorMax = new Vector2(1f, 1f);
            contentRT.pivot     = new Vector2(0.5f, 1f);
            contentRT.offsetMin = Vector2.zero;
            contentRT.offsetMax = Vector2.zero;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = contentRT;

            return contentGo.transform;
        }

        internal static Button AddCtrlBtn(Transform parent, string label, Action onClick,
            Color bg, float height = 52f, float fontSize = 18f)
        {
            var go = new GameObject("CB");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            AttachBtnLabel(go.transform, label, fontSize);
            return btn;
        }

        internal static GameObject MakeHRow(Transform parent, Color bg, float height)
        {
            var go = new GameObject("Row");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing              = 3f;
            hlg.padding              = new RectOffset(3, 3, 2, 2);
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            return go;
        }

        internal static Button AddBtnCell(Transform row, string label, float width,
            Action onClick, Color bg)
        {
            var go = new GameObject("Btn");
            go.transform.SetParent(row, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.minWidth       = width;
            le.preferredWidth = width;
            le.flexibleWidth  = 0f;
            AttachBtnLabel(go.transform, label, PlaytestUIStyles.FontNormal);
            return btn;
        }

        internal static void AddLblCell(Transform row, string text, float size,
            Color color, float fixedWidth)
        {
            var go = new GameObject("Lbl");
            go.transform.SetParent(row, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text          = text;
            t.fontSize      = size;
            t.color         = color;
            t.raycastTarget = false;
            t.overflowMode  = TextOverflowModes.Ellipsis;
            var le = go.AddComponent<LayoutElement>();
            if (fixedWidth > 0f)
            {
                le.minWidth       = fixedWidth;
                le.preferredWidth = fixedWidth;
                le.flexibleWidth  = 0f;
            }
            else
            {
                le.flexibleWidth = 1f;
            }
        }

        internal static Image AddIconCell(Transform row, Sprite sprite, float size = 24f)
        {
            var go = new GameObject("Icon");
            go.transform.SetParent(row, false);
            var img = go.AddComponent<Image>();
            img.sprite         = sprite;
            img.preserveAspect = true;
            img.color          = Color.white;
            var le = go.AddComponent<LayoutElement>();
            le.minWidth       = size;
            le.preferredWidth = size;
            le.minHeight      = size;
            le.preferredHeight = size;
            le.flexibleWidth  = 0f;
            return img;
        }

        internal static void AddEmptyRow(Transform parent, string text)
        {
            var go = new GameObject("Empty");
            go.transform.SetParent(parent, false);
            var t = go.AddComponent<TextMeshProUGUI>();
            t.text          = text;
            t.fontSize      = PlaytestUIStyles.FontSmall;
            t.color         = Color.gray;
            t.raycastTarget = false;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 32f;
            le.minHeight       = 32f;
        }

        internal static void AttachBtnLabel(Transform parent, string text, float fontSize)
        {
            var tGo = new GameObject("T");
            tGo.transform.SetParent(parent, false);
            var t = tGo.AddComponent<TextMeshProUGUI>();
            t.text          = text;
            t.fontSize      = fontSize;
            t.color         = Color.white;
            t.alignment     = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            var tr = tGo.GetComponent<RectTransform>();
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;
        }

        internal static void SetAnchors(GameObject go,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
        }

        internal static void ClearChildren(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--)
                UnityEngine.Object.DestroyImmediate(t.GetChild(i).gameObject);
        }
    }

    // Extension so CreateText().SetAnchorsOnParent(...) reads cleanly in panel Build methods
    internal static class TMPExtensions
    {
        internal static TextMeshProUGUI SetAnchorsOnParent(this TextMeshProUGUI t,
            Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var rt = t.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return t;
        }
    }
}
