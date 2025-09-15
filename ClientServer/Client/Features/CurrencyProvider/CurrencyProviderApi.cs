namespace Client
{
    interface ICurrencyProviderModel
    {
        int currencySlotsCount { get; }
        int GetCurrencySlotAmount(int slotIndex);
    }

    interface ICurrencyProviderController
    {
        void BuyCurrencySlot(int slotIndex);
    }
}
