using UnityEngine;
using UnityEngine.UI;
using MistikKiraathane.Core;
using MistikKiraathane.UI;
using MistikKiraathane.Market;
using MistikKiraathane.Boss;
using MistikKiraathane.Dice;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace MistikKiraathane.Core
{
    public class SceneBootstrapper : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        public static void BuildRuntimeScene()
        {
            var go = new GameObject("[SceneBootstrapper]");
            go.AddComponent<SceneBootstrapper>();
        }

        private void Awake()
        {
            Debug.Log("[BOOT DEBUG] SceneBootstrapper Awake");
            EventBus.ClearAll();

            // 1. Create Core Managers if not exist
            var gm = FindObjectOfType<GameManager>();
            if (gm == null)
            {
                var gmGo = new GameObject("[GameManager]");
                gm = gmGo.AddComponent<GameManager>();
                
                var tm  = gmGo.AddComponent<TurnManager>();
                var dm  = gmGo.AddComponent<DiceManager>();
                var mm  = gmGo.AddComponent<MarketManager>();
                var dsm = gmGo.AddComponent<DiceShopManager>();
                var bm  = gmGo.AddComponent<BossManager>();
                var gpm = gmGo.AddComponent<GlobalPassiveManager>();

                // Explicitly initialize GameManager so StartNewRun doesn't throw NRE
                gm.Initialize(tm, dm, mm, dsm, bm, gpm);

                // Add data initializer which will call StartNewRun in its Start()
                gmGo.AddComponent<RuntimeDataInitializer>();
            }

            // 2. Create Canvas if not exists
            var canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                var canvasGo = new GameObject("[MainCanvas]");
                canvas = canvasGo.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                
                var scaler = canvasGo.AddComponent<UnityEngine.UI.CanvasScaler>();
                scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                
                canvasGo.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                Debug.Log("[BOOT DEBUG] Canvas created");

                var eventSystem = new GameObject("[EventSystem]");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                
#if ENABLE_INPUT_SYSTEM
                eventSystem.AddComponent<InputSystemUIInputModule>();
#else
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
#endif
            }

            // 3. Playtest UI — fullscreen functional test interface (bypasses complex layout panels)
            var playtestUI = EnsureUI<PlaytestUI>("PlaytestUI", canvas.transform, AnchorPreset.FullStretch);
            Debug.Log("[BOOT DEBUG] PlaytestUI created");
            playtestUI.Initialize(gm);

            Debug.Log("[BOOT DEBUG] SceneBootstrapper done — managers and PlaytestUI wired.");
        }

        private T EnsureUI<T>(string name, Transform parent, AnchorPreset preset) where T : MonoBehaviour
        {
            var existing = FindObjectOfType<T>();
            if (existing != null) return existing;

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            
            var rect = go.AddComponent<RectTransform>();
            ApplyAnchorPreset(rect, preset);

            return go.AddComponent<T>();
        }

        private enum AnchorPreset
        {
            TopStretch,
            BottomStretch,
            LeftStretch,
            RightStretch,
            Center,
            TopCenter,
            FullStretch,
            None
        }

        private void ApplyAnchorPreset(RectTransform rect, AnchorPreset preset)
        {
            switch (preset)
            {
                case AnchorPreset.TopStretch: // HUD
                    rect.anchorMin = new Vector2(0, 1);
                    rect.anchorMax = new Vector2(1, 1);
                    rect.pivot = new Vector2(0.5f, 1);
                    rect.offsetMin = new Vector2(0, -60);
                    rect.offsetMax = new Vector2(0, 0);
                    break;
                case AnchorPreset.BottomStretch: // Buff Inventory
                    rect.anchorMin = new Vector2(0, 0);
                    rect.anchorMax = new Vector2(1, 0);
                    rect.pivot = new Vector2(0.5f, 0);
                    rect.offsetMin = new Vector2(300, 0); // Leave 300px for left/right
                    rect.offsetMax = new Vector2(-300, 200); 
                    break;
                case AnchorPreset.LeftStretch: // Dice Panel
                    rect.anchorMin = new Vector2(0, 0);
                    rect.anchorMax = new Vector2(0, 1);
                    rect.pivot = new Vector2(0, 0.5f);
                    rect.offsetMin = new Vector2(0, 0); // Spans full height behind bottom/top? 
                    rect.offsetMax = new Vector2(300, -60); // stops below HUD
                    break;
                case AnchorPreset.RightStretch: // Right Panel
                    rect.anchorMin = new Vector2(1, 0);
                    rect.anchorMax = new Vector2(1, 1);
                    rect.pivot = new Vector2(1, 0.5f);
                    rect.offsetMin = new Vector2(-300, 0);
                    rect.offsetMax = new Vector2(0, -60);
                    break;
                case AnchorPreset.Center: // Market
                    rect.anchorMin = new Vector2(0, 0);
                    rect.anchorMax = new Vector2(1, 1);
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    // Fill remaining area: left 300, right 300, top 60, bottom 200
                    rect.offsetMin = new Vector2(300, 200);
                    rect.offsetMax = new Vector2(-300, -60);
                    break;
                case AnchorPreset.TopCenter: // Boss UI
                    rect.anchorMin = new Vector2(0.5f, 1);
                    rect.anchorMax = new Vector2(0.5f, 1);
                    rect.pivot = new Vector2(0.5f, 1);
                    rect.sizeDelta = new Vector2(600, 150);
                    rect.anchoredPosition = new Vector2(0, -60);
                    break;
                case AnchorPreset.FullStretch:
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.pivot = new Vector2(0.5f, 0.5f);
                    rect.offsetMin = Vector2.zero;
                    rect.offsetMax = Vector2.zero;
                    break;
                case AnchorPreset.None:
                    // Relies on LayoutGroups
                    break;
            }
        }
    }
}
