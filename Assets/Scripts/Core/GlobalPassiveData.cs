using MistikKiraathane.Buffs;

namespace MistikKiraathane.Core
{
    public class GlobalPassiveData
    {
        public string id;
        public string displayName;
        public string description;
        public BuffRarity rarity;
        public int price;
        public string effectClassId;

        public static GlobalPassiveData Create(string id, string displayName, string description,
            BuffRarity rarity, int price, string effectClassId)
        {
            return new GlobalPassiveData
            {
                id            = id,
                displayName   = displayName,
                description   = description,
                rarity        = rarity,
                price         = price,
                effectClassId = effectClassId
            };
        }
    }
}
