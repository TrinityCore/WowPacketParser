using System;

namespace WowPacketParser.Enums
{
    [Flags]
    public enum ContactStatus
    {
        Offline = 0x00,
        Online  = 0x01,
        Afk     = 0x02,
        Dnd     = 0x04,
        Raf     = 0x08 // refer-a-friend link
    }
}
