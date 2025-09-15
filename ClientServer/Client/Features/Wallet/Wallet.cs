using Common;

namespace Client
{
    class Wallet
        : IWalletClient,
          IWalletModel
    {
        public int currencyAmount => _currencyAmount;

        int _currencyAmount;

        public Wallet(WalletClientInitInfo clientInitInfo)
        {
            _currencyAmount = clientInitInfo.currencyAmount;
        }

        public void CurrencyAmountChanged(int delta)
        {
            _currencyAmount += delta;
        }
    }
}
