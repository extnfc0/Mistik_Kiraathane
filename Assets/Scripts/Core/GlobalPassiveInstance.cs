namespace MistikKiraathane.Core
{
    public class GlobalPassiveInstance
    {
        public GlobalPassiveData data;
        public int purchasePrice;
        public int SellValue => purchasePrice / 2;

        public GlobalPassiveInstance(GlobalPassiveData data, int purchasePrice)
        {
            this.data          = data;
            this.purchasePrice = purchasePrice;
        }
    }
}
