using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    internal class PlaytestDetailPanel
    {
        private TextMeshProUGUI _bodyText;

        internal void Build(Transform parent)
        {
            PlaytestUIHelpers.CreateText("DetailTitle", parent,
                "■ DETAY", PlaytestUIStyles.FontTitle, new Color(0.75f, 0.75f, 1f))
                .SetAnchorsOnParent(new Vector2(0f, 1f), new Vector2(1f, 1f),
                    new Vector2(4f, -30f), new Vector2(-4f, 0f));

            var srGo = new GameObject("DetailScroll");
            srGo.transform.SetParent(parent, false);
            var srRT = srGo.AddComponent<RectTransform>();
            srRT.anchorMin = new Vector2(0f, 0f);
            srRT.anchorMax = new Vector2(1f, 1f);
            srRT.offsetMin = new Vector2(4f, 4f);
            srRT.offsetMax = new Vector2(-4f, -34f);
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

            var contentGo = new GameObject("DetailContent");
            contentGo.transform.SetParent(vpGo.transform, false);
            var contentRT = contentGo.AddComponent<RectTransform>();
            contentRT.anchorMin = new Vector2(0f, 1f);
            contentRT.anchorMax = new Vector2(1f, 1f);
            contentRT.pivot     = new Vector2(0.5f, 1f);
            contentRT.offsetMin = Vector2.zero;
            contentRT.offsetMax = Vector2.zero;
            contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            sr.content = contentRT;

            _bodyText = contentGo.AddComponent<TextMeshProUGUI>();
            _bodyText.text          = "(Bir öğe seçin veya [?] ile inceleyin)";
            _bodyText.fontSize       = PlaytestUIStyles.FontMicro;
            _bodyText.color          = Color.gray;
            _bodyText.raycastTarget  = false;
            _bodyText.enableWordWrapping = true;
        }

        internal void Refresh(
            BuffData inspectedMarketBuff,
            GlobalPassiveData inspectedGPOffer,
            GlobalPassiveInstance inspectedOwnedGP,
            DiceInstance selectedDice,
            DieFaceSlot selectedFace,
            BuffInstance selectedBuff)
        {
            if (inspectedMarketBuff != null) { ShowBuff(inspectedMarketBuff);                              return; }
            if (selectedBuff        != null) { ShowBuff(selectedBuff.buffData);                            return; }
            if (inspectedOwnedGP   != null) { ShowGP(inspectedOwnedGP.data, inspectedOwnedGP.SellValue);  return; }
            if (inspectedGPOffer   != null) { ShowGP(inspectedGPOffer, 0);                                return; }
            if (selectedFace       != null) { ShowFace(selectedFace);                                     return; }
            if (selectedDice       != null) { ShowDie(selectedDice);                                      return; }
            ShowEmpty();
        }

        private void ShowBuff(BuffData data)
        {
            if (_bodyText == null) return;
            string risk        = BuffDisplayHelper.GetRiskLabel(data);
            string restriction = BuffDisplayHelper.GetRestrictionLabel(data);
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<b>{data.displayName}</b>  [{data.rarity}]");
            sb.AppendLine($"Tür: {BuffDisplayHelper.GetTypeLabel(data)}");
            sb.AppendLine($"Tetik: {BuffDisplayHelper.GetTriggerLabel(data)}");
            sb.AppendLine($"Bağlantı: {BuffDisplayHelper.GetAttachLabel(data)}");
            sb.AppendLine($"Cap: {data.capacityCost}   Fiyat: {data.price}g");
            if (!string.IsNullOrEmpty(restriction)) sb.AppendLine($"Kısıt: {restriction}");
            if (!string.IsNullOrEmpty(risk))        sb.AppendLine($"Risk: {risk}");
            sb.AppendLine($"Geçerli Zar: {BuffDisplayHelper.GetValidDiceLabel(data)}");
            sb.AppendLine($"Yerleştirme: {BuffDisplayHelper.GetAttachInstruction(data)}");
            sb.AppendLine();
            sb.Append(data.description ?? "—");
            _bodyText.text  = sb.ToString();
            _bodyText.color = PlaytestUIStyles.RarityColor(data.rarity);
        }

        private void ShowDie(DiceInstance die)
        {
            if (_bodyText == null) return;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<b>{die.diceData.displayName}</b>  [{die.diceData.diceType}]");
            sb.AppendLine($"Yüzler: {die.diceData.maxValue}   Min: {die.diceData.minValue}");
            sb.AppendLine($"AP: {die.diceData.apCost}   Kapasite: {die.currentUsedCapacity}/{die.diceData.capacity}");
            sb.AppendLine($"Satın Alma: {die.diceData.purchaseCost}g");
            if (die.faces != null && die.faces.Count > 0)
            {
                sb.AppendLine();
                sb.AppendLine("Yüzler:");
                foreach (var face in die.faces)
                {
                    string state = face.attachedBuff != null
                        ? $"← {face.attachedBuff.buffData.displayName}"
                        : (face.isLocked ? "KİLİTLİ" : "boş");
                    sb.AppendLine($"  [{face.faceValue}] {face.TagsToDisplayString()}  {state}");
                }
            }
            _bodyText.text  = sb.ToString();
            _bodyText.color = Color.white;
        }

        private void ShowFace(DieFaceSlot face)
        {
            if (_bodyText == null) return;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<b>Yüz [{face.faceValue}]</b>");
            sb.AppendLine($"Etiketler: {face.TagsToDisplayString()}");
            string stateStr = face.isLocked ? "KİLİTLİ" : (face.attachedBuff != null ? "DOLU" : "BOŞ");
            sb.AppendLine($"Durum: {stateStr}");
            if (face.attachedBuff != null)
            {
                sb.AppendLine();
                sb.AppendLine($"Takılı: {face.attachedBuff.buffData.displayName}");
                sb.AppendLine($"Tür: {BuffDisplayHelper.GetTypeLabel(face.attachedBuff.buffData)}");
                sb.Append(BuffDisplayHelper.GetShortEffect(face.attachedBuff.buffData));
            }
            _bodyText.text  = sb.ToString();
            _bodyText.color = Color.cyan;
        }

        private void ShowGP(GlobalPassiveData data, int sellValue)
        {
            if (_bodyText == null) return;
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"<b>{data.displayName}</b>  [{data.rarity}]");
            sb.AppendLine($"Fiyat: {data.price}g");
            if (sellValue > 0) sb.AppendLine($"Satış: {sellValue}g");
            sb.AppendLine();
            sb.Append(data.description ?? "—");
            _bodyText.text  = sb.ToString();
            _bodyText.color = PlaytestUIStyles.RarityColor(data.rarity);
        }

        private void ShowEmpty()
        {
            if (_bodyText == null) return;
            _bodyText.text  = "(Bir öğe seçin veya [?] ile inceleyin)";
            _bodyText.color = Color.gray;
        }
    }
}
