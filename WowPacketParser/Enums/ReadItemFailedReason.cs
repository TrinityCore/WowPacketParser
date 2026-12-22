namespace WowPacketParser.Enums
{
    // any other value closes the text window without a message
    public enum ReadItemFailedReason
    {
        None        = 0, // the text is shown anyway
        Translating = 1  // the text is still being translated, followed by the delay in milliseconds
    }
}
