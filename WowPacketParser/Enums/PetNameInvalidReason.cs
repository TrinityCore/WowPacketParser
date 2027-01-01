namespace WowPacketParser.Enums
{
    // any other value is a generic "invalid characters" error
    public enum PetNameInvalidReason
    {
        NoName                                 = 2,
        TooShort                               = 3,
        TooLong                                = 4,
        MixedLanguages                         = 6,
        Profane                                = 7,
        Reserved                               = 8,
        ThreeConsecutive                       = 11,
        InvalidSpace                           = 12,
        ConsecutiveSpaces                      = 13,
        RussianConsecutiveSilentCharacters     = 14,
        RussianSilentCharacterAtBeginningOrEnd = 15,
        DeclensionDoesntMatchBaseName          = 16
    }
}
