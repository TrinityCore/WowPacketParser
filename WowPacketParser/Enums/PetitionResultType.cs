namespace WowPacketParser.Enums
{
    public enum PetitionResultType
    {
        Ok                 = 0,
        AlreadySigned      = 1,
        AlreadyInGuild     = 2,
        CantSignOwn        = 3,
        NeedMoreSignatures = 4,
        NotSameServer      = 5,
        PetitionFull       = 8,
        AlreadySignedOther = 10,
        RestrictedAccount  = 11
    }
}
