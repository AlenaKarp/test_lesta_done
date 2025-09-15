using System;
using System.Collections.Generic;
using Common;

namespace Client
{
    class Lootboxeses
        : ILootboxesClient,
          ILootboxesModel,
          ILootboxesController
    {
        public enum SlotState: byte
        {
            None = 0,
            InProgress = 1,
            ReadyToUnlock = 2,
        }

        public struct Slot
        {
            public SlotState state;
            public LootboxType type;
        }

        public Slot[] slots => _slots;

        readonly ILootboxesServer _server;
        LootboxContext[] _lootboxesSlotsInfo;
        Slot[] _slots;

        public Lootboxeses(LootboxesClientInitInfo clientInitInfo, ILootboxesServer server)
        {
            _server = server;

            RefreshSlots(clientInitInfo.lootboxesSlots);
        }

        public void RefreshSlots(LootboxContext[] _lootboxesSlots)
        {
            List<Slot> newSlots = new List<Slot>();

            foreach (LootboxContext lootboxContext in _lootboxesSlots)
            {
                if (lootboxContext.type == LootboxType.None)
                {
                    newSlots.Add(new Slot{state = SlotState.None, type = LootboxType.None});
                    continue;
                }

                newSlots.Add(new Slot{state = GetState(lootboxContext.unlockTimeUTC), type = lootboxContext.type});
            }

            _slots = newSlots.ToArray();
        }



        private SlotState GetState(DateTime unlockTimeUTC)
        {
            if(DateTime.Compare(DateTime.UtcNow, unlockTimeUTC) >= 0)
            {
                return SlotState.ReadyToUnlock;
            }

            return SlotState.InProgress;
        }

        public void OpenLootbox(int slotIndex)
        {
            _server.OpenLootbox(slotIndex);
        }
    }
}
