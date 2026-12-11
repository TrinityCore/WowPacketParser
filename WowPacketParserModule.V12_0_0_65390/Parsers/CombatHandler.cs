using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;

namespace WowPacketParserModule.V12_0_0_65390.Parsers
{
    public static class CombatHandler
    {
        [Parser(Opcode.SMSG_DUEL_WINNER, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleDuelWinner(Packet packet)
        {
            var beatenNameLen = packet.ReadBits(24);
            var winnerNameLen = packet.ReadBits(24);
            packet.ReadBit("Fled");

            packet.ReadUInt32("BeatenVirtualRealmAddress");
            packet.ReadUInt32("WinnerVirtualRealmAddress");

            packet.ReadDynamicString("BeatenName", beatenNameLen);
            packet.ReadDynamicString("WinnerName", winnerNameLen);
        }
    }
}
