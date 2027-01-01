using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V5_3_0_16981.Parsers
{
    public static class ReputationHandler
    {
        [Parser(Opcode.SMSG_INITIALIZE_FACTIONS)]
        public static void HandleInitializeFactions(Packet packet)
        {
            for (var i = 0; i < 256; i++)
            {
                packet.ReadUInt32("FactionStanding", i);
                packet.ReadByteE<ReputationFlags>("FactionFlags", i);
            }

            for (var i = 0; i < 256; i++)
                packet.ReadBit("FactionHasBonus");
        }
    }
}
