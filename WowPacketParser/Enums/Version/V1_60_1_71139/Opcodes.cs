using WowPacketParser.Misc;

namespace WowPacketParser.Enums.Version.V1_60_1_71139
{
    public static class Opcodes_1_60_1_71139
    {
        public static BiDictionary<Opcode, int> Opcodes(Direction direction)
        {
            switch (direction)
            {
                case Direction.ClientToServer:
                    return ClientOpcodes;
                case Direction.ServerToClient:
                    return ServerOpcodes;
                default:
                    return MiscOpcodes;
            }
        }

        private static readonly BiDictionary<Opcode, int> ClientOpcodes = new()
        {
            { Opcode.CMSG_AUTH_CONTINUED_SESSION , 0x460003 },
            { Opcode.CMSG_AUTH_SESSION , 0x460001 },
            { Opcode.CMSG_BATTLENET_REQUEST , 0x440126 },
            { Opcode.CMSG_ENTER_ENCRYPTED_MODE_ACK , 0x460005 },
            { Opcode.CMSG_WARDEN3_DATA , 0x440018 },
        };

        private static readonly BiDictionary<Opcode, int> ServerOpcodes = new()
        {
            { Opcode.SMSG_AUTH_CHALLENGE, 0x4E0000 },
            { Opcode.SMSG_BATTLENET_RESPONSE, 0x4702B1 },
            { Opcode.SMSG_COMPRESSED_PACKET, 0x4E000E },
            { Opcode.SMSG_ENTER_ENCRYPTED_MODE, 0x4E0004 },
            { Opcode.SMSG_GAME_TIME_SET, 0x4701B9 },
            { Opcode.SMSG_GAME_TIME_UPDATE, 0x4701B8 },
            { Opcode.SMSG_LOGIN_SET_TIME_SPEED, 0x4701BA },
            { Opcode.SMSG_MESSAGE_BOX, 0x47000A },
            { Opcode.SMSG_MULTIPLE_PACKETS, 0x4E000D },
            { Opcode.SMSG_PHASE_SHIFT_CHANGE, 0x47000C },
            { Opcode.SMSG_PRINT_NOTIFICATION, 0x47006E },
            { Opcode.SMSG_WARDEN3_DATA, 0x47000B },
            { Opcode.SMSG_WARDEN3_DISABLED, 0x4702CE },
            { Opcode.SMSG_WARDEN3_ENABLED, 0x4702CD },
        };

        private static readonly BiDictionary<Opcode, int> MiscOpcodes = new();
    }
}
