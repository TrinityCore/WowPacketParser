using DBCD.IO.Attributes;

namespace WowPacketParser.DBC.Structures.Midnight
{
    [DBFile("ItemSparse")]
    public sealed class ItemSparseEntry
    {
        [Index(true)]
        public uint ID;
        public string Description;
        public string Display3;
        public string Display2;
        public string Display1;
        public string Display;
        public int ExpansionID;
        public float DmgVariance;
        public int LimitCategory;
        public uint DurationInInventory;
        public float QualityModifier;
        public uint BagFamily;
        public int StartQuestID;
        public int LanguageID;
        public float ItemRange;
        [Cardinality(10)]
        public float[] StatPercentageOfSocket = new float[10];
        [Cardinality(10)]
        public int[] StatPercentEditor = new int[10];
        [Cardinality(10)]
        public int[] StatModifierBonusStat = new int[10];
        public int Stackable;
        public int MaxCount;
        public int MinReputation;
        public uint RequiredAbility;
        [Cardinality(2)]
        public int[] AllowableRace = new int[2];
        public uint SellPrice;
        public uint BuyPrice;
        public uint VendorStackCount;
        public float PriceVariance;
        public float PriceRandomValue;
        [Cardinality(5)]
        public int[] Flags = new int[5];
        public int OppositeFactionItemID;
        public int ModifiedCraftingReagentItemID;
        public int ContentTuningID;
        public int PlayerLevelToItemLevelCurveID;
        public int ItemLevelOffsetCurveID;
        public int ItemLevelOffsetItemLevel;
        public int ItemSquishEraID;
        public ushort ItemNameDescriptionID;
        public ushort RequiredTransmogHoliday;
        public ushort RequiredHoliday;
        public ushort GemProperties;
        public ushort SocketMatchEnchantmentID;
        public ushort TotemCategoryID;
        public ushort InstanceBound;
        [Cardinality(2)]
        public ushort[] ZoneBound = new ushort[2];
        public ushort ItemSet;
        public ushort LockID;
        public ushort PageID;
        public ushort ItemDelay;
        public ushort MinFactionID;
        public ushort RequiredSkillRank;
        public ushort RequiredSkill;
        public ushort ItemLevel;
        public short AllowableClass;
        public byte ArtifactID;
        public byte SpellWeight;
        public byte SpellWeightCategory;
        [Cardinality(3)]
        public byte[] SocketType = new byte[3];
        public byte SheatheType;
        public byte Material;
        public byte PageMaterialID;
        public byte Bonding;
        public byte DamageType;
        public byte ContainerSlots;
        public byte RequiredPVPMedal;
        public sbyte RequiredPVPRank;
        public sbyte RequiredLevel;
        public sbyte InventoryType;
        public sbyte OverallQualityID;
        public byte AmmoType;
    }
}
