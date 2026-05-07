using System.Collections.Generic;
using UnityEngine;
using MistikKiraathane.Core;
using MistikKiraathane.Buffs;

namespace MistikKiraathane.Boss
{
    /// <summary>
    /// Zabıta Baskını boss modifier.
    /// Seals 1 random equipped buff per turn (2 when HP < 40).
    /// Sealed buffs cannot activate that turn.
    /// Seals are cleared at end of turn.
    /// </summary>
    public class BossModifier_ZabitaBaskini : BossModifier
    {
        public override void ApplyManipulation(BossInstance boss, RunState runState)
        {
            if (!boss.isActive || boss.isDefeated) return;

            int sealCount = boss.GetCurrentSealCount();
            boss.ClearSeals();

            // Collect all equipped, non-spent buffs
            var equippedBuffs = runState.GetAllEquippedBuffs();
            var sealCandidates = equippedBuffs.FindAll(b => !b.isSpent);

            if (sealCandidates.Count == 0)
            {
                EventBus.FireLogMessage("Zabıta mühürleyecek buff bulamadı — tüm bufflar boşta veya harcandı.");
                return;
            }

            if (boss.currentHP < boss.bossData.enhancedSealThreshold && sealCount > 1)
            {
                EventBus.FireLogMessage($"HP {boss.bossData.enhancedSealThreshold} altına indi: Zabıta artık {sealCount} buff mühürlüyor.");
            }

            // Randomly seal buffs
            var shuffled = new List<BuffInstance>(sealCandidates);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                var temp = shuffled[i];
                shuffled[i] = shuffled[j];
                shuffled[j] = temp;
            }

            int sealed_ = 0;
            for (int i = 0; i < shuffled.Count && sealed_ < sealCount; i++)
            {
                var buff = shuffled[i];
                buff.isSealedThisTurn = true;
                boss.sealedBuffIds.Add(buff.uniqueId);
                sealed_++;
                EventBus.FireLogMessage($"Zabıta, {buff.buffData.displayName} buffını mühürledi.");
            }
        }

        public override void ClearManipulation(BossInstance boss, RunState runState)
        {
            // Unseal all buffs at end of turn
            var equippedBuffs = runState.GetAllEquippedBuffs();
            foreach (var buff in equippedBuffs)
            {
                buff.isSealedThisTurn = false;
            }
            boss.ClearSeals();
        }
    }
}
