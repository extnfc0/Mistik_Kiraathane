using System;

namespace MistikKiraathane.Market
{
    /// <summary>
    /// Represents one slot in the market.
    /// </summary>
    [Serializable]
    public class MarketSlot
    {
        public Buffs.BuffData buffData;
        public bool isSold;
        public int slotIndex;
        public int slotPrice; // Scaled price for this turn; never modify buffData.price directly.

        public MarketSlot(int index)
        {
            slotIndex = index;
            isSold = false;
        }
    }
}
