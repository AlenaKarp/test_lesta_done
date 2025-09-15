using System;
using Common;
using Storage;

namespace Server
{
    static class WalletSettings
    {
        public const int InitialCurrencyAmount = 30;
    }

    [Serializable]
    class WalletContext
    {
        public int currencyAmount;
    }

    class Wallet : IWalletController
    {
        readonly Repository _repository;
        readonly WalletContext _context;
        IWalletClient _client;

        public Wallet(Repository repository)
        {
            _repository = repository;

            _context = _repository.wallet.Read()
             ?? new WalletContext
                {
                    currencyAmount = WalletSettings.InitialCurrencyAmount
                };
        }

        public void EarnCurrency(int amount, WriteTransaction transaction)
        {
            ChangeCurrencyAmount(amount, transaction);
        }

        public void SpendCurrency(int amount, WriteTransaction transaction)
        {
            ChangeCurrencyAmount(-amount, transaction);
        }

        public WalletClientInitInfo GenerateClientInitInfo()
        {
            return new WalletClientInitInfo
            {
                currencyAmount = _context.currencyAmount
            };
        }

        public void SetClient(IWalletClient client)
        {
            _client = client;
        }

        void ChangeCurrencyAmount(int delta, WriteTransaction transaction)
        {
            int newCurrencyAmount = _context.currencyAmount + delta;

            if (newCurrencyAmount < 0)
            {
                throw new Exception("Illegal currency amount after change");
            }

            _context.currencyAmount = newCurrencyAmount;

            _repository.wallet.Write(_context, transaction);

            _client.CurrencyAmountChanged(delta);
        }
    }
}
