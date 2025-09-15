using Storage;

namespace Server
{
    interface IWalletController
    {
        void EarnCurrency(int amount, WriteTransaction transaction);
        void SpendCurrency(int amount, WriteTransaction transaction);
    }
}
