using MistikKiraathane.Buffs;
using MistikKiraathane.Dice;

namespace MistikKiraathane.UI
{
    internal static class BuffDisplayHelper
    {
        internal static string GetTypeLabel(BuffData data)
        {
            if (data == null) return "";
            switch (data.id)
            {
                case "BozukPara":       return "Passive / AP";
                case "TenekeTabla":     return "Passive / AP";
                case "KiraMakbuzu":     return "Passive / Economy";
                case "EsnafinDefteri":  return "Passive / Economy";
                case "KibritKutusu":    return "Face / Risk";
                case "RehinBileklik":   return "Passive / Risk";
                case "AynaKirigi":      return "Face / Order";
                case "PeygamberDevesi": return "Face / Echo";
            }
            if (data.isFaceAware) return "Face / Damage";
            switch (data.timing)
            {
                case BuffTiming.PreRoll:            return "Passive / Range";
                case BuffTiming.RollModifier:       return "Passive / Roll";
                case BuffTiming.RollOverride:       return "Passive / Override";
                case BuffTiming.PostRollAdditive:   return "Passive / Damage";
                case BuffTiming.NeighborModifier:   return "Passive / Order";
                case BuffTiming.PostRollMultiplier: return "Passive / Multiply";
                case BuffTiming.CriticalTrigger:    return "Passive / Echo";
                case BuffTiming.TurnEndGlobal:      return "Passive / Multiply";
                case BuffTiming.Defensive:          return "Passive / Defense";
                case BuffTiming.Utility:            return "Passive / Special";
                default:                            return "Passive";
            }
        }

        internal static string GetAttachLabel(BuffData data)
        {
            if (data == null) return "";
            if (!data.isFaceAware) return "Passive";
            switch (data.faceAttachRule)
            {
                case FaceAttachRule.AnyFace:     return "Any Face";
                case FaceAttachRule.OddFaceOnly: return "Odd Face";
                case FaceAttachRule.EvenFaceOnly:return "Even Face";
                case FaceAttachRule.MaxFaceOnly: return "Max Face";
                case FaceAttachRule.LowFaceOnly: return "Low Face";
                case FaceAttachRule.HighFaceOnly:return "High Face";
                default:                         return "Any Face";
            }
        }

        internal static string GetTriggerLabel(BuffData data)
        {
            if (data == null) return "";
            if (data.isFaceAware) return "Attached face rolls";
            switch (data.timing)
            {
                case BuffTiming.PreRoll:            return "Before roll";
                case BuffTiming.RollModifier:       return "On roll";
                case BuffTiming.RollOverride:       return "On roll";
                case BuffTiming.PostRollAdditive:   return "On roll";
                case BuffTiming.NeighborModifier:   return "On roll";
                case BuffTiming.PostRollMultiplier: return "On roll";
                case BuffTiming.CriticalTrigger:    return "On max roll";
                case BuffTiming.TurnEndGlobal:      return "Turn end";
                case BuffTiming.Defensive:          return "On damage";
                case BuffTiming.Economy:            return "Turn end";
                case BuffTiming.Utility:
                    switch (data.id)
                    {
                        case "KiraMakbuzu":    return "Turn end";
                        case "EsnafinDefteri": return "Turn start";
                        case "RehinBileklik":  return "On reroll / turn end";
                        case "FalcininKuresi": return "On roll (choice)";
                        default:               return "On effect";
                    }
                default: return "On effect";
            }
        }

        internal static string GetShortEffect(BuffData data)
        {
            if (data == null) return "";
            string desc = data.description ?? "";
            int dashIdx = desc.IndexOf(" — ");
            if (dashIdx >= 0)
                desc = desc.Substring(dashIdx + 3);
            else
            {
                int sDashIdx = desc.IndexOf(" - ");
                if (sDashIdx >= 0) desc = desc.Substring(sDashIdx + 3);
            }
            desc = desc.Replace("\n", " ").Trim();
            if (desc.Length > 120) desc = desc.Substring(0, 117) + "...";
            return desc;
        }

        internal static string GetRiskLabel(BuffData data)
        {
            if (data == null) return "";
            switch (data.id)
            {
                case "KibritKutusu":  return "RISK: fail -5g";
                case "RehinBileklik": return "RISK: fail -5g";
                default:              return "";
            }
        }

        internal static string GetRestrictionLabel(BuffData data)
        {
            if (data == null) return "";
            return data.d20Only ? "D20 Only" : "";
        }

        internal static string GetValidDiceLabel(BuffData data)
        {
            if (data == null) return "";
            if (data.d20Only) return "D20 Only";
            switch (data.minDiceType)
            {
                case DiceType.D8:  return "D8+";
                case DiceType.D12: return "D12+";
                case DiceType.D20: return "D20 Only";
                default:           return "Any Die";
            }
        }

        internal static string GetAttachInstruction(BuffData data)
        {
            if (data == null) return "";
            if (!data.isFaceAware) return "Bir zar seçin, ardından ZAR'A TAK kullanın.";
            switch (data.faceAttachRule)
            {
                case FaceAttachRule.AnyFace:     return "Bir zar ve boş yüz seçin, ardından YUZE TAK kullanın.";
                case FaceAttachRule.OddFaceOnly: return "Bir zar ve Tek sayı yüzü seçin, ardından YUZE TAK kullanın.";
                case FaceAttachRule.EvenFaceOnly:return "Bir zar ve Çift sayı yüzü seçin, ardından YUZE TAK kullanın.";
                case FaceAttachRule.MaxFaceOnly: return "Bir zar ve Maks yüzü seçin, ardından YUZE TAK kullanın.";
                case FaceAttachRule.LowFaceOnly: return "Bir zar ve Düşük yüzü seçin, ardından YUZE TAK kullanın.";
                case FaceAttachRule.HighFaceOnly:return "Bir zar ve Yüksek yüzü seçin, ardından YUZE TAK kullanın.";
                default:                         return "Bir zar ve uygun yüz seçin, ardından YUZE TAK kullanın.";
            }
        }

        internal static string GetCompactTags(BuffData data)
        {
            if (data == null) return "";
            var sb = new System.Text.StringBuilder();
            if (data.isFaceAware)
                sb.Append($"[Face] [{GetAttachLabel(data)}]");
            else
                sb.Append("[Passive]");
            if (data.d20Only) sb.Append(" [D20]");
            if (!string.IsNullOrEmpty(GetRiskLabel(data))) sb.Append(" [RISK]");
            return sb.ToString();
        }
    }
}
