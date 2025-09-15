namespace Common
{
    public class WalletClientInitInfo
    {
        public int currencyAmount;
    }

    public interface IWalletClient
    {
        void CurrencyAmountChanged(int delta);
    }
}
