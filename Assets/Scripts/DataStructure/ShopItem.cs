namespace DataStructure
{
    // TODO: for backward campability, we need to implement older versions (class ShopItemV1, class ShopItemV2, ...)
    [System.Serializable]
    public class ShopItem
    {
        public uint Version;
        public string ItemId;
        public string Category;
        public int Price;
    }
}