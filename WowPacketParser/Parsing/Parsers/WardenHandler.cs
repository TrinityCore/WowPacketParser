using System;
using WowPacketParser.Enums;
using WowPacketParser.Misc;

namespace WowPacketParser.Parsing.Parsers
{
    public static class WardenHandler
    {
        [Parser(Opcode.SMSG_WARDEN_DATA)]
        public static void HandleServerWardenData(Packet packet)
        {
            if (!IsPlainServerData(packet))
            {
                ReadEncryptedData(packet);
                return;
            }

            var opcode = packet.ReadByteE<WardenServerOpcode>("Warden Server Opcode");

            packet.SetPosition(0);

            switch (opcode)
            {
                case WardenServerOpcode.ModuleInfo:
                {
                    packet.ReadByte();
                    packet.ReadBytes("Module MD5", 16);
                    packet.ReadBytes("Module RC4", 16);
                    packet.ReadUInt32("Module Length");
                    break;
                }
                case WardenServerOpcode.ModuleChunk:
                {
                    packet.ReadByte();

                    var length = packet.ReadUInt16("Chunk Length");
                    packet.ReadBytes("Module Chunk", length);
                    break;
                }
                case WardenServerOpcode.CheatChecks:
                {
                    packet.ReadByte();

                    byte length;
                    while ((length = packet.ReadByte()) != 0)
                    {
                        packet.ReadBytes("String", length);
                    }

                    packet.ReadBytes("Checks", (int)(packet.Length - packet.Position));
                    break;
                }
                case WardenServerOpcode.Data:
                {
                    while (packet.CanRead())
                    {
                        packet.ReadByte();

                        var length = packet.ReadUInt16("Data Length");
                        packet.ReadInt32("Data Checksum");
                        packet.ReadBytes("Data", length);
                    }
                    break;
                }
                case WardenServerOpcode.Seed:
                {
                    packet.ReadByte();
                    packet.ReadBytes("Seed", 16);
                    break;
                }
            }
        }

        [Parser(Opcode.CMSG_WARDEN_DATA)]
        public static void HandleClientWardenData(Packet packet)
        {
            if (!IsPlainClientData(packet))
            {
                ReadEncryptedData(packet);
                return;
            }

            var opcode = packet.ReadByteE<WardenClientOpcode>("Warden Client Opcode");

            switch (opcode)
            {
                case WardenClientOpcode.CheatCheckResults:
                {
                    var length = packet.ReadUInt16("Check Result Length");
                    packet.ReadInt32("Check Result Checksum");
                    packet.ReadBytes("Check Results", length);

                    break;
                }
                case WardenClientOpcode.TransformedSeed:
                {
                    packet.ReadBytes("SHA1 Seed", 20);
                    break;
                }
            }
        }

        // Warden data has its own separate encryption layer and is usually still encrypted at this point.
        // The structure is only trusted if it matches the expected packet length.
        private static bool IsPlainServerData(Packet packet)
        {
            var data = packet.GetStream(0);
            if (data.Length == 0)
                return false;

            switch ((WardenServerOpcode)data[0])
            {
                case WardenServerOpcode.ModuleInfo:
                    return data.Length == 1 + 16 + 16 + 4;
                case WardenServerOpcode.ModuleChunk:
                    return data.Length >= 3 && data.Length == 3 + BitConverter.ToUInt16(data, 1);
                case WardenServerOpcode.CheatChecks:
                {
                    var pos = 1;
                    while (pos < data.Length && data[pos] != 0)
                    {
                        var end = pos + 1 + data[pos];
                        if (end > data.Length)
                            return false;

                        for (++pos; pos < end; ++pos)
                            if (data[pos] < 0x20 || data[pos] > 0x7E)
                                return false;
                    }
                    return pos < data.Length;
                }
                case WardenServerOpcode.Data:
                {
                    var pos = 0;
                    while (pos + 7 <= data.Length)
                        pos += 7 + BitConverter.ToUInt16(data, pos + 1);
                    return pos == data.Length;
                }
                case WardenServerOpcode.Seed:
                    return data.Length == 1 + 16;
                default:
                    return false;
            }
        }

        private static bool IsPlainClientData(Packet packet)
        {
            var data = packet.GetStream(0);
            if (data.Length == 0)
                return false;

            return (WardenClientOpcode)data[0] switch
            {
                WardenClientOpcode.ModuleLoadFailed => data.Length == 1,
                WardenClientOpcode.ModuleLoaded => data.Length == 1,
                WardenClientOpcode.CheatCheckResults => data.Length >= 7 && data.Length == 7 + BitConverter.ToUInt16(data, 1),
                WardenClientOpcode.TransformedSeed => data.Length == 1 + 20,
                _ => false
            };
        }

        private static void ReadEncryptedData(Packet packet)
        {
            packet.ReadBytes("Encrypted Data", (int)(packet.Length - packet.Position));
        }

        [Parser(Opcode.SMSG_CHECK_FOR_BOTS)]
        public static void HandleCheckForBots(Packet packet)
        {
            ReadCheatCheckDecryptionBlock(packet);
        }

        [Parser(Opcode.CMSG_BOT_DETECTED)]
        public static void HandleBotDetected(Packet packet)
        {
            packet.ReadBool("Glider 1 Detected");
            packet.ReadBool("Glider 2 Detected");
            packet.ReadBool("Inner Space Detected");
            packet.ReadBytes(20); // Hash
        }

        [Parser(Opcode.CMSG_BOT_DETECTED2)]
        public static void HandleBotDetected2(Packet packet)
        {
            packet.ReadInt32("Unk Int32");
        }

        public static void ReadCheatCheckDecryptionBlock(Packet packet)
        {
            packet.ReadBytes("ARC4 Key", 16);
        }
    }
}
