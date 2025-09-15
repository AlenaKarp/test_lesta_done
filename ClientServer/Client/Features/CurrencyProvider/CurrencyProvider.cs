using System;
using Common;

namespace Client
{
    class CurrencyProvider
        : ICurrencyProviderModel,
          ICurrencyProviderController
    {
        public int currencySlotsCount => _currencySlots.Length;

        readonly int[] _currencySlots;
        readonly ICurrencyProviderServer _server;

        public CurrencyProvider(CurrencyProviderClientInitInfo clientInitInfo, ICurrencyProviderServer server)
        {
            _currencySlots = clientInitInfo.currencySlots;
            _server = server;
        }

        public void BuyCurrencySlot(int slotIndex)
        {
            _server.ProvideCurrency(slotIndex);
        }

        public int GetCurrencySlotAmount(int slotIndex)
        {
            if (slotIndex < 0
             || slotIndex >= _currencySlots.Length)
            {
                throw new Exception($"Invalid slot index {slotIndex}");
            }

            return _currencySlots[slotIndex];
        }
    }
}
