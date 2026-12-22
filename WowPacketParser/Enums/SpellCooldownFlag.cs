using System;

namespace WowPacketParser.Enums
{
    [Flags]
    public enum SpellCooldownFlag : byte
    {
        None                  = 0x00,
        IncludeGcd            = 0x01, // also starts the global cooldown
        IncludeEventCooldowns = 0x02, // also starts the cooldown of spells that would otherwise wait for an event
        LossOfControlUi       = 0x04, // Shows interrupt cooldown in loss of control ui
        OnHold                = 0x08  // Forces cooldown to behave as if was started on event, even if spell is not flagged as such
    }
}
