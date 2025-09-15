using System;

namespace Common
{
    [Serializable]
    public enum LootboxType : byte
    {
        None = 0,
        Big = 1,
        Small = 2,
    }

    [Serializable]
    public struct LootboxContext
    {
        public LootboxType type;
        public DateTime unlockTimeUTC;
    }

    public class LootboxesClientInitInfo
    {
        public LootboxContext[] lootboxesSlots;
    }

    public interface ILootboxesServer
    {
        void OpenLootbox(int slotIndex);
    }

    public interface ILootboxesClient
    {
        void RefreshSlots(LootboxContext[] _lootboxesSlots);
    }
}
