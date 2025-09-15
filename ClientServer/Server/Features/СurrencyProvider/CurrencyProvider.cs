using System;
using Common;
using Storage;

namespace Server
{
    static class CurrencyProviderSettings
    {
        public static readonly int[] CurrencySlots =
        {
            10,
            25
        };
    }

    class CurrencyProvider : ICurrencyProviderServer
    {
        readonly IWalletController _wallet;

        public CurrencyProvider(IWalletController wallet)
        {
            _wallet = wallet;
        }

        public void ProvideCurrency(int slotIndex)
        {
            if (slotIndex < 0
             || slotIndex >= CurrencyProviderSettings.CurrencySlots.Length)
            {
                throw new Exception($"Invalid slot index {slotIndex}");
            }

            var transaction = new WriteTransaction();

            int delta = CurrencyProviderSettings.CurrencySlots[slotIndex];
            _wallet.EarnCurrency(delta, transaction);

            transaction.Write();
        }

        public CurrencyProviderClientInitInfo GenerateClientInitInfo()
        {
            return new CurrencyProviderClientInitInfo
            {
                currencySlots = CurrencyProviderSettings.CurrencySlots
            };
        }
    }
}
