using WowPacketParser.Enums;
using WowPacketParser.Misc;
using WowPacketParser.Parsing;
using WowPacketParser.Proto;
using WowPacketParser.Store;
using WowPacketParser.Store.Objects;

namespace WowPacketParserModule.V12_0_0_65390.Parsers
{
    public static class CreatureHandler
    {
        public static PacketQueryCreatureResponse ReadCreatureStats(uint creatureId, Packet packet, params object[] indexes)
        {
            var response = new PacketQueryCreatureResponse { Entry = creatureId, HasData = true };

            var creature = new CreatureTemplate { Entry = creatureId };

            packet.ResetBitReader();
            var titleLen = packet.ReadBits(11);
            var titleAltLen = packet.ReadBits(11);
            var cursorNameLen = packet.ReadBits(6);
            creature.RacialLeader = response.Leader = packet.ReadBit("Leader");

            var stringLens = new int[4][];
            for (var i = 0; i < 4; ++i)
            {
                stringLens[i] = new int[2];
                stringLens[i][0] = (int)packet.ReadBits(11);
                stringLens[i][1] = (int)packet.ReadBits(11);
            }

            for (var i = 0; i < 4; ++i)
            {
                var name = packet.ReadDynamicString("Name", stringLens[i][0], i);
                var nameAlt = packet.ReadDynamicString("NameAlt", stringLens[i][1], i);
                if (i == 0)
                {
                    creature.Name = response.Name = name;
                    creature.FemaleName = response.NameAlt = nameAlt;
                }
            }

            creature.TypeFlags = packet.ReadUInt32E<CreatureTypeFlag>("Type Flags");
            response.TypeFlags = (uint?)creature.TypeFlags ?? 0;
            creature.TypeFlags2 = response.TypeFlags2 = packet.ReadUInt32("Creature Type Flags 2");
            creature.TypeFlags3 = response.TypeFlags3 = packet.ReadUInt32("Creature Type Flags 3");
            creature.Type = packet.ReadByteE<CreatureType>("CreatureType");
            creature.Family = packet.ReadInt32E<CreatureFamily>("CreatureFamily");
            creature.Rank = packet.ReadSByteE<CreatureRank>("Classification");

            response.Type = (int?)creature.Type ?? 0;
            response.Family = (int?)creature.Family ?? 0;
            response.Rank = (int?)creature.Rank ?? 0;

            creature.KillCredits = new uint?[2];
            for (var i = 0; i < 2; ++i)
            {
                creature.KillCredits[i] = (uint)packet.ReadInt32("ProxyCreatureID", i);
                response.KillCredits.Add(creature.KillCredits[i] ?? 0);
            }

            var displayIdCount = packet.ReadUInt32("DisplayIdCount");
            packet.ReadSingle("TotalProbability");

            for (var i = 0; i < displayIdCount; ++i)
            {
                var model = new CreatureTemplateModel
                {
                    CreatureID = creatureId,
                    Idx = (uint)i
                };

                model.CreatureDisplayID = (uint)packet.ReadInt32("CreatureDisplayID", i);
                model.DisplayScale = packet.ReadSingle("DisplayScale", i);
                model.Probability = packet.ReadSingle("Probability", i);

                response.Models.Add(model.CreatureDisplayID ?? 0);
                Storage.CreatureTemplateModels.Add(model, packet.TimeSpan);
            }

            creature.HealthModifier = response.HpMod = packet.ReadSingle("HpMulti");
            creature.ManaModifier = response.ManaMod = packet.ReadSingle("EnergyMulti");

            var questItems = packet.ReadUInt32("QuestItems");
            var questCurrencies = packet.ReadUInt32("QuestCurrencies");
            creature.MovementID = response.MovementId = (uint)packet.ReadInt32("CreatureMovementInfoID");
            creature.HealthScalingExpansion = packet.ReadInt32E<ClientType>("HealthScalingExpansion");
            response.HpScalingExp = (uint?) creature.HealthScalingExpansion ?? 0;
            creature.RequiredExpansion = packet.ReadInt32E<ClientType>("RequiredExpansion");
            response.Expansion = (uint?) creature.RequiredExpansion ?? 0;
            creature.VignetteID = (uint)packet.ReadInt32("VignetteID");
            creature.UnitClass = (uint)packet.ReadInt32E<Class>("UnitClass");
            creature.CreatureDifficultyID = packet.ReadInt32("CreatureDifficultyID");
            creature.WidgetSetID = packet.ReadInt32("WidgetSetID");
            creature.WidgetSetUnitConditionID = packet.ReadInt32("WidgetSetUnitConditionID");
            creature.SubName = response.Title = packet.ReadDynamicString("Title", titleLen);
            creature.TitleAlt = response.TitleAlt = packet.ReadDynamicString("TitleAlt", titleAltLen);
            creature.IconName = response.IconName = packet.ReadDynamicString("CursorName", cursorNameLen);

            for (var i = 0u; i < questItems; ++i)
            {
                var questItem = new CreatureTemplateQuestItem
                {
                    CreatureEntry = creatureId,
                    Idx = i,
                    ItemId = (uint)packet.ReadInt32<ItemId>("QuestItem", i)
                };

                questItem.DifficultyID = WowPacketParser.Parsing.Parsers.MovementHandler.CurrentDifficultyID;

                Storage.CreatureTemplateQuestItems.Add(questItem, packet.TimeSpan);
                response.QuestItems.Add(questItem.ItemId ?? 0);
            }

            for (var i = 0u; i < questCurrencies; ++i)
            {
                var questCurrency = new CreatureTemplateQuestCurrency
                {
                    CreatureId = creatureId,
                    CurrencyId = packet.ReadInt32<CurrencyId>("QuestCurrency", i)
                };

                Storage.CreatureTemplateQuestCurrencies.Add(questCurrency, packet.TimeSpan);
                response.QuestCurrencies.Add(questCurrency.CurrencyId ?? 0);
            }

            packet.AddSniffData(StoreNameType.Unit, (int)creatureId, "QUERY_RESPONSE");

            if (ClientLocale.PacketLocale != LocaleConstant.enUS)
            {
                var localesCreature = new CreatureTemplateLocale
                {
                    ID = creatureId,
                    Name = creature.Name,
                    NameAlt = creature.FemaleName,
                    Title = creature.SubName,
                    TitleAlt = creature.TitleAlt
                };

                Storage.LocalesCreatures.Add(localesCreature, packet.TimeSpan);
            }

            Storage.CreatureTemplates.Add(creature.Entry.Value, creature, packet.TimeSpan);

            var creatureTemplateDifficultyWDB = new CreatureTemplateDifficultyWDB
            {
                Entry = creature.Entry,
                DifficultyID = WowPacketParser.Parsing.Parsers.MovementHandler.CurrentDifficultyID,
                HealthScalingExpansion = creature.HealthScalingExpansion,
                HealthModifier = creature.HealthModifier,
                ManaModifier = creature.ManaModifier,
                CreatureDifficultyID = creature.CreatureDifficultyID,
                TypeFlags = creature.TypeFlags,
                TypeFlags2 = creature.TypeFlags2,
                TypeFlags3 = creature.TypeFlags3
            };
            creatureTemplateDifficultyWDB = WowPacketParser.SQL.SQLDatabase.CheckCreatureTemplateDifficultyWDBFallbacks(creatureTemplateDifficultyWDB, creatureTemplateDifficultyWDB.DifficultyID);
            Storage.CreatureTemplateDifficultiesWDB.Add(creatureTemplateDifficultyWDB);

            var objectName = new ObjectName
            {
                ObjectType = StoreNameType.Unit,
                ID = (int)creatureId,
                Name = creature.Name
            };
            Storage.ObjectNames.Add(objectName, packet.TimeSpan);

            return response;
        }

        public static PacketQueryCreatureResponse ReadCreatureQueryResult(Packet packet, params object[] indexes)
        {
            var creatureid = packet.ReadUInt32("CreatureID", indexes);
            var result = packet.ReadByte("Result", indexes);
            if (result == 0)
                return ReadCreatureStats(creatureid, packet, indexes, "Stats");

            return new PacketQueryCreatureResponse { Entry = creatureid, HasData = false };
        }

        [Parser(Opcode.CMSG_QUERY_CREATURE, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCreatureQuery(Packet packet)
        {
            var count = packet.ReadBits(6);
            for (var i = 0u; i < count; ++i)
                packet.ReadInt32("CreatureID", i);
        }

        [HasSniffData]
        [Parser(Opcode.SMSG_QUERY_CREATURE_RESPONSE, ClientVersionBuild.V12_1_7_71138)]
        public static void HandleCreatureQueryResponse(Packet packet)
        {
            var responses = packet.Holder.QueryCreatureResponses = new PacketQueryCreatureResponses();

            var count = packet.ReadBits(6);
            for (var i = 0u; i < count; ++i)
                responses.Responses.Add(ReadCreatureQueryResult(packet, "Results"));
        }
    }
}
