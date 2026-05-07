using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;

namespace MistikKiraathane.UI
{
    public class TurnPanelUI : MonoBehaviour
    {
        private GameManager _gm;

        public void Initialize(GameManager gm)
        {
            _gm = gm;
            
            // Create a VerticalLayoutGroup to hold the buttons if not exists
            var layout = GetComponent<VerticalLayoutGroup>();
            if (layout == null)
            {
                layout = gameObject.AddComponent<VerticalLayoutGroup>();
                layout.spacing = 10;
                layout.childAlignment = TextAnchor.UpperCenter;
                layout.childControlWidth = true;
                layout.childControlHeight = false;
                layout.childForceExpandHeight = false;
            }

            var layoutElem = gameObject.GetComponent<LayoutElement>();
            if (layoutElem == null)
            {
                layoutElem = gameObject.AddComponent<LayoutElement>();
                layoutElem.minHeight = 150;
            }

            // Create buttons
            CreateButton("Zar Atma Fazına Geç", () => {
                Debug.Log("[PHASE DEBUG] Enter Roll Phase button clicked");
                _gm.turnManager.EnterRollPhase();
            });
            CreateButton("Turu Bitir", () => {
                Debug.Log("[PHASE DEBUG] End Turn button clicked");
                _gm.turnManager.EndTurn();
            });
            CreateButton("Pas Geç", () => {
                Debug.Log("[PHASE DEBUG] Pass Turn button clicked");
                _gm.turnManager.PassTurn();
            });
        }

        private void CreateButton(string label, UnityEngine.Events.UnityAction action)
        {
            var btnGo = new GameObject(label + "Btn");
            btnGo.transform.SetParent(this.transform, false);
            
            var btn = btnGo.AddComponent<Button>();
            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.2f, 0.6f, 0.2f, 1f); // Greenish
            
            var txtGo = new GameObject("Text");
            txtGo.transform.SetParent(btnGo.transform, false);
            var txt = txtGo.AddComponent<TextMeshProUGUI>();
            txt.text = label;
            txt.fontSize = 18;
            txt.color = Color.white;
            txt.alignment = TextAlignmentOptions.Center;
            
            var txtRect = txtGo.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            
            var rect = btnGo.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, 40);
            
            btn.onClick.AddListener(action);
        }
    }
}
