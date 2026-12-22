namespace WowPacketParser.Enums
{
    // any other value is a generic "unable to refund that item" error
    public enum ItemPurchaseRefundResult
    {
        Ok            = 0,
        InventoryFull = 10,
        CurrencyFull  = 11
    }
}
