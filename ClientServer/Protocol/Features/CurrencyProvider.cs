namespace Common
{
    public class CurrencyProviderClientInitInfo
    {
        public int[] currencySlots;
    }

    public interface ICurrencyProviderServer
    {
        void ProvideCurrency(int slotIndex);
    }
}
