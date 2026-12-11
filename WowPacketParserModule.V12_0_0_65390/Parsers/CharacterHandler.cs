using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParserModule.V10_0_0_46181.Parsers;

namespace WowPacketParserModule.V12_0_0_65390.Parsers
{
    public static class CharacterHandler
    {
        public static void ReadClassUnlockData(Packet packet, params object[] idx)
        {
            packet.ReadSByteE<Class>("RaceID", idx);
            packet.ReadUInt32("AchievementID", idx);

            packet.ResetBitReader();
            packet.ReadBit("HasExpansion", idx);
            packet.ReadBit("HasUnlockedAchievement", idx);
            packet.ReadBit("HasEntitlement", idx);
        }

        public static void ReadRaceUnlockData(Packet packet, params object[] idx)
        {
            packet.ReadSByteE<Race>("RaceID", idx);

            var classCount = packet.ReadUInt32();
            for (var i = 0u; i < classCount; ++i)
                ReadClassUnlockData(packet, idx, "ClassUnlocks");

            packet.ResetBitReader();
            packet.ReadBit("HasExpansion", idx);
            packet.ReadBit("HasUnlockedAchievement", idx);
            packet.ReadBit("HasHeritageArmorUnlockAchievement", idx);
            packet.ReadBit("HasEntitlement", idx);
            packet.ReadBit("HideRaceOnClient", idx);
            packet.ReadBit("FactionBalanceDisabled", idx);
            packet.ReadBit("DoesNotHaveAvailableClasses", idx);
        }

        [Parser(Opcode.SMSG_ENUM_CHARACTERS_RESULT, ClientVersionBuild.V12_1_0_69214)]
        public static void HandleEnumCharactersResult(Packet packet)
        {
            packet.ReadBit("Success");
            packet.ReadBit("Realmless");
            packet.ReadBit("IsDeletedCharacters");
            packet.ReadBit("IsNewPlayerRestrictionSkipped");
            packet.ReadBit("IsNewPlayerRestricted");
            packet.ReadBit("IsNewPlayer");
            packet.ReadBit("IsTrialAccountRestricted");
            packet.ReadBit("IsAccountLapsedPlayer");
            var hasDisabledClassesMask = packet.ReadBit("HasDisabledClassesMask");
            packet.ReadBit("ForceCharacterListSort");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V12_1_7_71138))
            {
                packet.ReadBit("SDModelsEnabled");
                packet.ReadBit("IsPreferredLocality");
                packet.ReadBit("ShowSubscriptionInterstitial");
            }

            var charsCount = packet.ReadUInt32("CharactersCount");
            var regionwideCharsCount = packet.ReadUInt32("RegionwideCharactersCount");
            packet.ReadInt32("MaxCharacterLevel");
            var raceUnlockCount = packet.ReadUInt32("RaceUnlockCount");
            var unlockedConditionalAppearanceCount = packet.ReadUInt32("UnlockedConditionalAppearanceCount");
            var raceLimitDisablesCount = packet.ReadUInt32("RaceLimitDisablesCount");
            var warbandGroupsCount = packet.ReadUInt32("WarbandGroupsCount");

            if (hasDisabledClassesMask)
                packet.ReadUInt32("DisabledClassesMask");

            for (var i = 0u; i < charsCount; ++i)
                V11_0_0_55666.Parsers.CharacterHandler.ReadCharacterListEntry(packet, i, "Characters");

            for (var i = 0u; i < regionwideCharsCount; ++i)
                V11_0_0_55666.Parsers.CharacterHandler.ReadRegionwideCharacterListEntry(packet, i, "RegionwideCharacters");

            for (var i = 0u; i < raceUnlockCount; ++i)
                ReadRaceUnlockData(packet, i, "RaceUnlockData");

            for (var i = 0u; i < unlockedConditionalAppearanceCount; ++i)
                V8_0_1_27101.Parsers.CharacterHandler.ReadUnlockedConditionalAppearance(packet, "UnlockedConditionalAppearances", i);

            for (var i = 0u; i < raceLimitDisablesCount; i++)
                V11_0_0_55666.Parsers.CharacterHandler.ReadRaceLimitDisableInfo(packet, "RaceLimitDisableInfo", i);

            for (var i = 0u; i < warbandGroupsCount; ++i)
                V11_0_0_55666.Parsers.CharacterHandler.ReadWarbandGroup(packet, i, "WarbandGroups");
        }

        [Parser(Opcode.CMSG_CREATE_CHARACTER, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCreateCharacter(Packet packet)
        {
            var nameLen = packet.ReadBits(6);
            var hasTemplateSet = packet.ReadBit("HasTemplateSet");
            packet.ReadBit("IsTrialBoost");
            packet.ReadBit("UseNPE");
            packet.ReadBit("HardcoreSelfFound");
            var surnameLen = packet.ReadBits(9);

            packet.ReadByteE<Race>("RaceID");
            packet.ReadByteE<Class>("ClassID");
            packet.ReadByteE<Gender>("SexID");

            var customizationCount = packet.ReadUInt32();

            packet.ReadInt32("TimerunningSeasonID");

            packet.ReadWoWString("Name", nameLen);
            packet.ReadWoWString("Surname", surnameLen);

            if (hasTemplateSet)
                packet.ReadInt32("TemplateSetID");

            for (var i = 0u; i < customizationCount; ++i)
                V9_0_1_36216.Parsers.CharacterHandler.ReadChrCustomizationChoice(packet, "Customizations", i);
        }

        [Parser(Opcode.CMSG_CHARACTER_RENAME_REQUEST, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCharacterRenameRequest(Packet packet)
        {
            packet.ReadPackedGuid128("Guid");

            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(6);
            packet.ReadWoWString("NewName", nameLen);
            packet.ReadWoWString("NewSurname", surnameLen);
        }

        [Parser(Opcode.SMSG_CHARACTER_RENAME_RESULT, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCharacterRenameResult(Packet packet)
        {
            packet.ReadUInt32("Result");

            var hasGuid = packet.ReadBit();
            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(9);

            if (hasGuid)
                packet.ReadPackedGuid128("Guid");

            packet.ReadWoWString("Name", nameLen);
            packet.ReadWoWString("Surname", surnameLen);
        }

        [Parser(Opcode.SMSG_GENERATE_RANDOM_CHARACTER_NAME_RESULT, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleGenerateRandomCharacterNameResponse(Packet packet)
        {
            packet.ReadBit("Success");
            var nameLength = packet.ReadBits(6);
            var surnameLength = packet.ReadBits(9);

            packet.ReadWoWString("Name", nameLength);
            packet.ReadWoWString("Surname", surnameLength);
        }

        [Parser(Opcode.CMSG_CHECK_CHARACTER_NAME_AVAILABILITY, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCheckCharacterNameAvailability(Packet packet)
        {
            packet.ReadUInt32("SequenceIndex");

            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(9);
            packet.ReadWoWString("Name", nameLen);
            packet.ReadWoWString("Surname", surnameLen);
        }

        [Parser(Opcode.CMSG_SET_PLAYER_DECLINED_NAMES, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleSetPlayerDeclinedNames(Packet packet)
        {
            packet.ReadPackedGuid128("Player");

            var nameLen = new uint[5];
            var surnameLen = new uint[5];
            for (var i = 0; i < 5; ++i)
            {
                nameLen[i] = packet.ReadBits(7);
                surnameLen[i] = packet.ReadBits(7);
            }

            for (var i = 0; i < 5; ++i)
            {
                packet.ReadWoWString("DeclinedName", nameLen[i], i);
                packet.ReadWoWString("DeclinedSurname", surnameLen[i], i);
            }
        }

        [Parser(Opcode.CMSG_CHAR_CUSTOMIZE, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleClientCharCustomize(Packet packet)
        {
            packet.ReadPackedGuid128("CharGUID");

            packet.ReadByte("SexID");
            var customizationCount = packet.ReadUInt32("CustomizationCount");

            for (var j = 0u; j < customizationCount; ++j)
                V9_0_1_36216.Parsers.CharacterHandler.ReadChrCustomizationChoice(packet, "Customizations", j);

            packet.ResetBitReader();
            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(9);
            packet.ReadWoWString("CharName", nameLen);
            packet.ReadWoWString("Surname", surnameLen);
        }

        [Parser(Opcode.SMSG_CHAR_CUSTOMIZE_SUCCESS, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleServerCharCustomize(Packet packet)
        {
            packet.ReadPackedGuid128("CharGUID");
            packet.ReadByte("SexID");

            var customizationCount = packet.ReadUInt32();
            for (var j = 0u; j < customizationCount; ++j)
                V9_0_1_36216.Parsers.CharacterHandler.ReadChrCustomizationChoice(packet, "Customizations", j);

            packet.ResetBitReader();
            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(9);
            packet.ReadWoWString("CharName", nameLen);
            packet.ReadWoWString("Surname", surnameLen);
        }

        [Parser(Opcode.CMSG_CHAR_RACE_OR_FACTION_CHANGE, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCharRaceOrFactionChange(Packet packet)
        {
            packet.ReadBit("FactionChange");

            var nameLen = packet.ReadBits(6);
            var surnameLen = packet.ReadBits(9);

            packet.ReadPackedGuid128("Guid");
            packet.ReadByte("SexID");
            packet.ReadByteE<Race>("RaceID");
            packet.ReadByteE<Race>("InitialRaceID");
            var customizationsCount = packet.ReadUInt32("CustomizationsCount");
            packet.ReadWoWString("Name", nameLen);
            packet.ReadWoWString("Surname", surnameLen);

            for (var i = 0; i < customizationsCount; i++)
                V9_0_1_36216.Parsers.CharacterHandler.ReadChrCustomizationChoice(packet, "Customizations", i);
        }

        [Parser(Opcode.SMSG_CHAR_FACTION_CHANGE_RESULT, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCharFactionChangeResult(Packet packet)
        {
            packet.ReadUInt32("Result");
            packet.ReadPackedGuid128("Guid");

            var hasDisplay = packet.ReadBit();
            if (hasDisplay)
            {
                packet.ResetBitReader();
                var nameLength = packet.ReadBits(6);
                var surnameLen = packet.ReadBits(9);

                packet.ReadByte("SexID");
                packet.ReadByte("RaceID");
                var customizationCount = packet.ReadUInt32();
                packet.ReadWoWString("Name", nameLength);
                packet.ReadWoWString("Surname", surnameLen);

                for (var j = 0u; j < customizationCount; ++j)
                    V9_0_1_36216.Parsers.CharacterHandler.ReadChrCustomizationChoice(packet, "Customizations", j);
            }
        }

        [Parser(Opcode.SMSG_INSPECT_RESULT, ClientVersionBuild.V12_1_0_69214)]
        public static void HandleInspectResult(Packet packet)
        {
            V9_0_1_36216.Parsers.CharacterHandler.ReadPlayerModelDisplayInfo(packet, "DisplayInfo");
            var glyphCount = packet.ReadUInt32("GlyphsCount");
            var talentCount = packet.ReadUInt32("TalentsCount");
            var pvpTalentCount = packet.ReadUInt32("PvpTalentsCount");
            V10_0_0_46181.Parsers.CharacterHandler.ReadClassicTalentInfoUpdate(packet, "TalentInfo");
            packet.ReadInt32("ItemLevel");

            for (var i = 0u; i < 9; i++)
                V10_0_0_46181.Parsers.CharacterHandler.ReadPVPBracketData(packet, i, "PVPBracketData");

            packet.ReadByte("LifetimeMaxRank");
            packet.ReadUInt16("TodayHK");
            packet.ReadUInt16("YesterdayHK");
            packet.ReadUInt32("LifetimeHK");
            packet.ReadUInt32("HonorLevel");
            packet.ReadUInt32("HonorCurrent");
            packet.ReadUInt32("HonorNextLevel");
            packet.ReadInt32("Level", "TraitInspectData");
            packet.ReadInt32("ChrSpecializationID", "TraitInspectData");
            TraitHandler.ReadTraitConfig(packet, "TraitInspectData", "Traits");
            if (ClientVersion.AddedInVersion(ClientVersionBuild.V12_1_7_71138))
            {
                var legacyTraitsCount = packet.ReadUInt32();
                for (var i = 0; i < legacyTraitsCount; ++i)
                    TraitHandler.ReadTraitEntry(packet, "LegacyTraits", i);
            }

            for (int i = 0; i < glyphCount; i++)
                packet.ReadUInt16("Glyphs", i);

            for (int i = 0; i < talentCount; i++)
                packet.ReadUInt16("Talents", i);

            for (int i = 0; i < pvpTalentCount; i++)
                packet.ReadUInt16("PvpTalents", i);

            packet.ResetBitReader();
            var hasGuildData = packet.ReadBit("HasGuildData");
            var hasAzeriteLevel = packet.ReadBit("HasAzeriteLevel");

            if (hasGuildData)
            {
                packet.ReadPackedGuid128("GuildGUID");
                packet.ReadInt32("NumGuildMembers");
                packet.ReadInt32("GuildAchievementPoints");
            }

            if (hasAzeriteLevel)
                packet.ReadInt32("AzeriteLevel");
        }
    }
}
