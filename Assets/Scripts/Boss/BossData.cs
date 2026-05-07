using UnityEngine;

namespace MistikKiraathane.Boss
{
    /// <summary>
    /// ScriptableObject data definition for a boss.
    /// </summary>
    [CreateAssetMenu(fileName = "NewBoss", menuName = "MistikKiraathane/BossData")]
    public class BossData : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string displayName;

        [Header("Stats")]
        public int maxHP;
        public int activateOnTurn;

        [Header("Manipulation")]
        public int sealCount = 1;
        public int enhancedSealThreshold = 40;
        public int enhancedSealCount = 2;

        [Header("Rewards")]
        public int goldReward = 20;

        public static BossData Create(string id, string displayName, int maxHP,
            int activateOnTurn, int sealCount, int enhancedSealThreshold,
            int enhancedSealCount, int goldReward)
        {
            var data = CreateInstance<BossData>();
            data.id = id;
            data.displayName = displayName;
            data.maxHP = maxHP;
            data.activateOnTurn = activateOnTurn;
            data.sealCount = sealCount;
            data.enhancedSealThreshold = enhancedSealThreshold;
            data.enhancedSealCount = enhancedSealCount;
            data.goldReward = goldReward;
            data.name = $"BossData_{id}";
            return data;
        }
    }
}
