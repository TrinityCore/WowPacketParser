namespace WowPacketParser.Enums
{
    public enum SellResult
    {
        Ok                   = 0,
        CantFindItem         = 1,
        CantSellItem         = 2,
        VendorHatesYou       = 3,
        DoNotOwnItem         = 4,
        Unk                  = 5, // silent error: the sale is rejected without any message
        OnlyEmptyBag         = 6,
        VendorDoesNotBuy     = 7,
        MustRepairDurability = 8,
        InternalBagError     = 9
    }
}
