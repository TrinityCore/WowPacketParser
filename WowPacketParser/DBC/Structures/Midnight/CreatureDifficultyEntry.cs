using DBCD.IO.Attributes;

namespace WowPacketParser.DBC.Structures.Midnight
{
    [DBFile("CreatureDifficulty")]
    public sealed class CreatureDifficultyEntry
    {
        [Index(true)]
        public uint ID;
        public int LevelMin;
        public int LevelMax;
        public int LevelDeltaMin;
        public int LevelDeltaMax;
        public ushort FactionTemplateID;
        public int ContentTuningID;
        [Cardinality(9)]
        public int[] Flags = new int[9];
        [Relation(typeof(uint), true)]
        public int CreatureID;
    }
}
