using System;

namespace WowPacketParser.Enums
{
    [Flags]
    public enum ContactListFlag
    {
        None    = 0x00,
        Friends = 0x01,
        Ignored = 0x02,
        Muted   = 0x04
    }
}
