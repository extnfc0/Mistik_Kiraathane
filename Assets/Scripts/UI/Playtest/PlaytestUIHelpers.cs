using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MistikKiraathane.UI
{
    internal static class PlaytestUIHelpers
    {
        // ── Anchored region ────────────────────────────────────────────────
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

        // ── Text ───────────────────────────────────────────────────────────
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

        // ── Button ─────────────────────────────────────────────────────────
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

        // ── Scroll area ────────────────────────────────────────────────────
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
            vlg.spacing              = 10f;  // was 6
            vlg.padding              = new RectOffset(8, 8, 8, 8);  // was (4,4,4,4)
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

        // ── Control button (LayoutElement, VLG child) ──────────────────────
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

        // ── HRow ───────────────────────────────────────────────────────────
        internal static GameObject MakeHRow(Transform parent, Color bg, float height)
        {
            var go = new GameObject("Row");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing              = 6f;  // was 3
            hlg.padding              = new RectOffset(8, 8, 4, 4);  // was (3,3,2,2)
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
            t.color         = PlaytestUIStyles.TextDisabled;
            t.raycastTarget = false;
            t.alignment     = TextAlignmentOptions.Center;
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

        // ── Card block ─────────────────────────────────────────────────────
        // headerStrip: if non-clear, prepend a 4px colored accent strip at top.
        // Returns the card's VLG content container (children go inside it).
        internal static (GameObject card, Transform body) CreateCard(
            Transform parent, Color bg, Color border, float minHeight = 0f,
            Color headerStrip = default)
        {
            // Outer frame (border color) — 2px border via padding
            var frame = new GameObject("CardFrame");
            frame.transform.SetParent(parent, false);
            frame.AddComponent<Image>().color = border;
            var frameLe = frame.AddComponent<LayoutElement>();
            if (minHeight > 0f) { frameLe.preferredHeight = minHeight; frameLe.minHeight = minHeight; }
            var frameVlg = frame.AddComponent<VerticalLayoutGroup>();
            frameVlg.padding              = new RectOffset(2, 2, 2, 2);  // was (1,1,1,1) → 2px border
            frameVlg.spacing              = 0f;
            frameVlg.childControlWidth    = true;
            frameVlg.childControlHeight   = true;
            frameVlg.childForceExpandWidth  = true;
            frameVlg.childForceExpandHeight = true;
            frame.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Optional header strip (4px accent bar)
            if (headerStrip != default && headerStrip != Color.clear)
            {
                var strip = new GameObject("HeaderStrip");
                strip.transform.SetParent(frame.transform, false);
                strip.AddComponent<Image>().color = headerStrip;
                var stripLE = strip.AddComponent<LayoutElement>();
                stripLE.preferredHeight = 4f;
                stripLE.minHeight       = 4f;
            }

            // Inner body
            var body = new GameObject("CardBody");
            body.transform.SetParent(frame.transform, false);
            body.AddComponent<Image>().color = bg;
            var bodyVlg = body.AddComponent<VerticalLayoutGroup>();
            bodyVlg.padding              = new RectOffset(10, 10, 6, 6);  // inner padding 8→10
            bodyVlg.spacing              = 6f;  // was 4
            bodyVlg.childControlWidth    = true;
            bodyVlg.childControlHeight   = true;
            bodyVlg.childForceExpandWidth  = true;
            bodyVlg.childForceExpandHeight = false;
            body.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            return (frame, body.transform);
        }

        // ── Badge (pill label) ─────────────────────────────────────────────
        internal static TextMeshProUGUI CreateBadge(Transform parent,
            string text, Color bg, Color fg, float fontSize = 13f)  // default was 12 → 13
        {
            var go = new GameObject("Badge");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var le = go.AddComponent<LayoutElement>();
            le.flexibleWidth = 0f;
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.padding = new RectOffset(8, 8, 4, 4);  // was (6,6,2,2)
            hlg.childControlWidth  = true;
            hlg.childControlHeight = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = false;
            go.AddComponent<ContentSizeFitter>().horizontalFit = ContentSizeFitter.FitMode.PreferredSize;

            var tGo = new GameObject("T");
            tGo.transform.SetParent(go.transform, false);
            var t = tGo.AddComponent<TextMeshProUGUI>();
            t.text             = text;
            t.fontSize         = fontSize;
            t.color            = fg;
            t.raycastTarget    = false;
            t.fontStyle        = FontStyles.Bold;
            t.characterSpacing = 2f;  // NEW
            return t;
        }

        // ── Screen header bar ──────────────────────────────────────────────
        internal static TextMeshProUGUI CreateScreenHeader(Transform parent,
            string text, Color bg = default)
        {
            var go = new GameObject("ScreenHeader");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg == default ? PlaytestUIStyles.BgHeader : bg;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 36f;
            le.minHeight       = 36f;
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.padding              = new RectOffset(12, 8, 4, 4);
            hlg.childControlWidth    = true;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = true;
            hlg.childForceExpandHeight = true;

            var tGo = new GameObject("T");
            tGo.transform.SetParent(go.transform, false);
            var t = tGo.AddComponent<TextMeshProUGUI>();
            t.text          = text;
            t.fontSize      = PlaytestUIStyles.FontTitle;
            t.color         = PlaytestUIStyles.TextHeader;
            t.fontStyle     = FontStyles.Bold;
            t.raycastTarget = false;
            return t;
        }

        // ── Progress bar ───────────────────────────────────────────────────
        // Returns the fill Image so the caller can set fillAmount or width.
        internal static (GameObject track, Image fill) CreateProgressBar(
            Transform parent, Color trackColor, Color fillColor, float height = 10f)
        {
            var track = new GameObject("ProgressTrack");
            track.transform.SetParent(parent, false);
            track.AddComponent<Image>().color = trackColor;
            var le = track.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            le.flexibleWidth   = 1f;

            var fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(track.transform, false);
            var fillImg = fillGo.AddComponent<Image>();
            fillImg.color = fillColor;
            fillImg.type  = Image.Type.Filled;
            fillImg.fillMethod    = Image.FillMethod.Horizontal;
            fillImg.fillOrigin    = 0; // left
            fillImg.fillAmount    = 0f;
            var fillRT = fillGo.GetComponent<RectTransform>();
            fillRT.anchorMin = Vector2.zero;
            fillRT.anchorMax = Vector2.one;
            fillRT.offsetMin = new Vector2(1f, 1f);
            fillRT.offsetMax = new Vector2(-1f, -1f);

            return (track, fillImg);
        }

        // ── Resource row (icon-glyph + large value + small label) ──────────
        // All children go into the parent (assumed to be a VLG).
        internal static TextMeshProUGUI CreateResourceRow(Transform parent,
            string icon, string value, string label,
            Color valueColor, float valueSize = 20f)
        {
            var row = new GameObject("ResRow");
            row.transform.SetParent(parent, false);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing              = 6f;
            hlg.padding              = new RectOffset(0, 0, 1, 1);
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = row.AddComponent<LayoutElement>();
            le.preferredHeight = valueSize + 8f;
            le.minHeight       = valueSize + 8f;

            // Icon glyph
            var iconGo = new GameObject("Icon");
            iconGo.transform.SetParent(row.transform, false);
            var iconT = iconGo.AddComponent<TextMeshProUGUI>();
            iconT.text          = icon;
            iconT.fontSize      = valueSize;
            iconT.color         = valueColor;
            iconT.raycastTarget = false;
            iconT.alignment     = TextAlignmentOptions.MidlineLeft;
            var iconLE = iconGo.AddComponent<LayoutElement>();
            iconLE.preferredWidth = valueSize + 4f;
            iconLE.minWidth       = valueSize + 4f;

            // Value
            var valGo = new GameObject("Val");
            valGo.transform.SetParent(row.transform, false);
            var valT = valGo.AddComponent<TextMeshProUGUI>();
            valT.text          = value;
            valT.fontSize      = valueSize;
            valT.color         = valueColor;
            valT.fontStyle     = FontStyles.Bold;
            valT.raycastTarget = false;
            valT.alignment     = TextAlignmentOptions.MidlineLeft;
            var valLE = valGo.AddComponent<LayoutElement>();
            valLE.flexibleWidth = 1f;

            // Label
            var lblGo = new GameObject("Lbl");
            lblGo.transform.SetParent(row.transform, false);
            var lblT = lblGo.AddComponent<TextMeshProUGUI>();
            lblT.text          = label;
            lblT.fontSize      = PlaytestUIStyles.FontMicro;
            lblT.color         = PlaytestUIStyles.TextSecondary;
            lblT.raycastTarget = false;
            lblT.alignment     = TextAlignmentOptions.MidlineRight;
            var lblLE = lblGo.AddComponent<LayoutElement>();
            lblLE.preferredWidth = 52f;
            lblLE.minWidth       = 52f;

            return valT; // caller stores this for Refresh()
        }

        // ── Horizontal badge + label row ───────────────────────────────────
        internal static (TextMeshProUGUI badge, TextMeshProUGUI title) CreateBadgeTitleRow(
            Transform parent, string badgeText, Color badgeBg, Color badgeFg,
            string titleText, Color titleColor, float titleSize = 15f)
        {
            var row = new GameObject("BadgeTitleRow");
            row.transform.SetParent(parent, false);
            var hlg = row.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing              = 6f;
            hlg.padding              = new RectOffset(0, 0, 0, 0);
            hlg.childControlWidth    = false;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = false;
            hlg.childForceExpandHeight = true;
            var le = row.AddComponent<LayoutElement>();
            le.preferredHeight = titleSize + 8f;
            le.minHeight       = titleSize + 8f;

            var badge = CreateBadge(row.transform, badgeText, badgeBg, badgeFg, 11f);
            var titleLe = badge.transform.parent.GetComponent<LayoutElement>();
            if (titleLe == null) titleLe = badge.transform.parent.gameObject.AddComponent<LayoutElement>();

            var titleGo = new GameObject("Title");
            titleGo.transform.SetParent(row.transform, false);
            var titleT = titleGo.AddComponent<TextMeshProUGUI>();
            titleT.text          = titleText;
            titleT.fontSize      = titleSize;
            titleT.color         = titleColor;
            titleT.fontStyle     = FontStyles.Bold;
            titleT.raycastTarget = false;
            titleT.alignment     = TextAlignmentOptions.MidlineLeft;
            var titleLE = titleGo.AddComponent<LayoutElement>();
            titleLE.flexibleWidth = 1f;

            return (badge, titleT);
        }

        // ── Section divider line ───────────────────────────────────────────
        internal static void CreateDivider(Transform parent)
        {
            var go = new GameObject("Divider");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = PlaytestUIStyles.Divider;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 1f;
            le.minHeight       = 1f;
        }

        // ── Phase badge (large pill for left rail) ─────────────────────────
        internal static TextMeshProUGUI CreatePhaseBadge(Transform parent,
            string phaseText, Color bg)
        {
            var go = new GameObject("PhaseBadge");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = 38f;  // was 32
            le.minHeight       = 38f;
            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.padding              = new RectOffset(12, 12, 6, 6);  // was (8,8,4,4)
            hlg.childControlWidth    = true;
            hlg.childControlHeight   = true;
            hlg.childForceExpandWidth  = true;
            hlg.childForceExpandHeight = true;

            var tGo = new GameObject("T");
            tGo.transform.SetParent(go.transform, false);
            var t = tGo.AddComponent<TextMeshProUGUI>();
            t.text          = phaseText;
            t.fontSize      = PlaytestUIStyles.FontNormal;  // was FontSmall
            t.color         = Color.white;
            t.fontStyle     = FontStyles.Bold;
            t.alignment     = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            return t;
        }

        // ── Full-width action button in VLG ────────────────────────────────
        internal static Button CreateActionButton(Transform parent,
            string label, Action onClick, Color bg, float height = 46f, float fontSize = 16f)
        {
            var go = new GameObject("ActionBtn");
            go.transform.SetParent(parent, false);
            go.AddComponent<Image>().color = bg;
            var btn = go.AddComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
            // Bold label with letter spacing
            var tGo = new GameObject("T");
            tGo.transform.SetParent(go.transform, false);
            var t = tGo.AddComponent<TextMeshProUGUI>();
            t.text             = label;
            t.fontSize         = fontSize;
            t.color            = Color.white;
            t.fontStyle        = FontStyles.Bold;
            t.characterSpacing = 3f;
            t.alignment        = TextAlignmentOptions.Center;
            t.raycastTarget    = false;
            var tr = tGo.GetComponent<RectTransform>();
            tr.anchorMin = Vector2.zero;
            tr.anchorMax = Vector2.one;
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;
            return btn;
        }

        // ── Spacer ─────────────────────────────────────────────────────────
        internal static void AddSpacer(Transform parent, float height = 6f)
        {
            var go = new GameObject("Spacer");
            go.transform.SetParent(parent, false);
            var le = go.AddComponent<LayoutElement>();
            le.preferredHeight = height;
            le.minHeight       = height;
        }

        // ── Flexible height spacer (for pushing nav to bottom) ─────────────
        internal static void AddFlexSpacer(Transform parent)
        {
            var go = new GameObject("FlexSpacer");
            go.transform.SetParent(parent, false);
            var le = go.AddComponent<LayoutElement>();
            le.flexibleHeight = 1f;
            le.minHeight      = 0f;
        }
    }

    // Extension so CreateText().SetAnchorsOnParent(...) reads cleanly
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
