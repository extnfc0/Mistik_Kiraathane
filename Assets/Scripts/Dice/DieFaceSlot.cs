using System;
using System.Collections.Generic;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Dice
{
    /// <summary>
    /// A single face slot on a die. Each die has one slot per face value.
    /// Holds an optional attached buff and a set of descriptive tags.
    /// Generated automatically when a DiceInstance is created.
    /// </summary>
    [Serializable]
    public class DieFaceSlot
    {
        public int faceValue;
        public List<FaceTag> tags;
        public BuffInstance attachedBuff;
        public bool isLocked;
        public string lockedReason;

        public DieFaceSlot(int value, int maxValue)
        {
            faceValue    = value;
            tags         = new List<FaceTag>();
            attachedBuff = null;
            isLocked     = false;
            lockedReason = null;
            AssignTags(value, maxValue);
        }

        private void AssignTags(int value, int maxValue)
        {
            if (value == 1)        tags.Add(FaceTag.Min);
            if (value == maxValue) tags.Add(FaceTag.Max);

            if (value % 2 != 0) tags.Add(FaceTag.Odd);
            else                tags.Add(FaceTag.Even);

            switch (maxValue)
            {
                case 6:
                    if      (value <= 2) tags.Add(FaceTag.Low);
                    else if (value <= 4) tags.Add(FaceTag.Mid);
                    else                 tags.Add(FaceTag.High);
                    break;
                case 8:
                    if      (value <= 3) tags.Add(FaceTag.Low);
                    else if (value <= 5) tags.Add(FaceTag.Mid);
                    else                 tags.Add(FaceTag.High);
                    break;
                case 12:
                    if      (value <= 4) tags.Add(FaceTag.Low);
                    else if (value <= 8) tags.Add(FaceTag.Mid);
                    else                 tags.Add(FaceTag.High);
                    break;
                case 20:
                    if      (value <= 7)  tags.Add(FaceTag.Low);
                    else if (value <= 13) tags.Add(FaceTag.Mid);
                    else                  tags.Add(FaceTag.High);
                    break;
                default:
                    int third = maxValue / 3;
                    if      (value <= third)      tags.Add(FaceTag.Low);
                    else if (value <= third * 2)  tags.Add(FaceTag.Mid);
                    else                          tags.Add(FaceTag.High);
                    break;
            }
        }

        public bool HasTag(FaceTag tag)
        {
            return tags != null && tags.Contains(tag);
        }

        public string TagsToDisplayString()
        {
            if (tags == null || tags.Count == 0) return "";
            return string.Join(" ", tags);
        }
    }
}
