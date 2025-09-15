using System;
using System.Collections.Generic;
using Common;
using Storage;

namespace Server
{
    static class LootboxesSettings
    {
        public const int SlotsAmount = 2;
        public const int WinCountToBigLootbox = 4;
    }

    static class SingleLootboxSettings
    {
        public struct Content
        {
            public LootboxType type;
            public int currencyAmount;
        }

        public const double SecondsToUnlock = 20;

        public static readonly Content[] LootboxContent =
        {
            new ()
            {
                type = LootboxType.Big,
                currencyAmount = 100,
            },
            new ()
            {
                type = LootboxType.Small,
                currencyAmount = 20,
            },
        };
    }

    [Serializable]
    class LootboxesContext
    {
        public LootboxContext[] lootboxes;
    }

    class Lootboxes
        : ILootboxesController,
          ILootboxesServer
    {
        readonly Repository _repository;
        readonly IWalletController _wallet;
        readonly LootboxesContext _context;
        ILootboxesClient _client;

        List<LootboxesTimer> _lootboxesTimers;

        public Lootboxes(Repository repository, IWalletController wallet)
        {
            _repository = repository;
            _wallet = wallet;

            _context = _repository.lootboxes.Read()
                       ?? new LootboxesContext(){lootboxes = new LootboxContext[LootboxesSettings.SlotsAmount]};

            InitTimers();
        }

        private void InitTimers()
        {
            _lootboxesTimers = new List<LootboxesTimer>();

            for (int i = 0; i < _context.lootboxes.Length; i++)
            {
                if (DateTime.Compare(DateTime.UtcNow, _context.lootboxes[i].unlockTimeUTC) >= 0)
                {
                    continue;
                }

                TimeSpan timeToUnlock = DateTime.UtcNow - _context.lootboxes[i].unlockTimeUTC;
                double secondsToUnlock = timeToUnlock.TotalSeconds;

                if (secondsToUnlock > 0)
                {
                    _lootboxesTimers.Add(new LootboxesTimer(SetTimerExpired, secondsToUnlock));
                }
            }
        }

        internal LootboxesClientInitInfo GenerateClientInitInfo()
        {
            return new LootboxesClientInitInfo
            {
                lootboxesSlots = _context.lootboxes,
            };
        }

        public void SetClient(ILootboxesClient client)
        {
            _client = client;
        }

        public void AddLootbox(int winMatchesCount, WriteTransaction transaction)
        {
            if (TryGetFreeSlotIndex(out int freeSlotIndex) == false)
            {
                return;
            }

            _context.lootboxes[freeSlotIndex] = new LootboxContext()
            {
                unlockTimeUTC = DateTime.UtcNow.AddSeconds(SingleLootboxSettings.SecondsToUnlock),
                type = winMatchesCount % LootboxesSettings.WinCountToBigLootbox == 0
                    ? LootboxType.Big
                    : LootboxType.Small
            };

            _lootboxesTimers.Add(new LootboxesTimer(SetTimerExpired, SingleLootboxSettings.SecondsToUnlock));

            _client.RefreshSlots(_context.lootboxes);

            _repository.lootboxes.Write(_context, transaction);
        }

        private void SetTimerExpired(LootboxesTimer timer)
        {
            _lootboxesTimers.Remove(timer);

            _client.RefreshSlots(_context.lootboxes);
        }

        private bool TryGetFreeSlotIndex(out int slotIndex)
        {
            for(int i = 0; i < _context.lootboxes.Length; i++)
            {
                if (_context.lootboxes[i].type == LootboxType.None)
                {
                    slotIndex = i;
                    return true;
                }
            }

            slotIndex = -1;
            return false;
        }

        public void OpenLootbox(int slotIndex)
        {
            var transaction = new WriteTransaction();

            if (_context.lootboxes == null)
            {
                throw new Exception("Wrong lootbox amount");
            }

            if (slotIndex < 0
                || slotIndex >= _context.lootboxes.Length)
            {
                throw new Exception($"Invalid slot index {slotIndex}");
            }

            int currencyAmount = GetCurrencyAmount(_context.lootboxes[slotIndex].type);

            _wallet.EarnCurrency(currencyAmount, transaction);

            _context.lootboxes[slotIndex] = new LootboxContext();

            _repository.lootboxes.Write(_context, transaction);

            _client.RefreshSlots(_context.lootboxes);

            transaction.Write();
        }

        private int GetCurrencyAmount(LootboxType type)
        {
            for (int i = 0; i < SingleLootboxSettings.LootboxContent.Length; i++)
            {
                if (SingleLootboxSettings.LootboxContent[i].type == type)
                {
                    return SingleLootboxSettings.LootboxContent[i].currencyAmount;
                }
            }

            throw new Exception($"Wrong lootbox type {type}");
        }
    }
}
