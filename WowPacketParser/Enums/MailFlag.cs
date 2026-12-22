using System;

namespace WowPacketParser.Enums
{
    [Flags]
    public enum MailFlag
    {
        None           = 0x000,
        Read           = 0x001,
        Returned       = 0x002,
        Copied         = 0x004,
        CashOnDelivery = 0x008,
        Unk10          = 0x010,
        Unk20          = 0x020,
        Unk40          = 0x040,
        Unk80          = 0x080,
        CalendarInvite = 0x100,
        NotReturnable  = 0x200,
        Unk400         = 0x400
    }
}
