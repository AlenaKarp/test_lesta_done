using Common;

namespace Client
{
    class Features
    {
        public IMatchesModel matchesModel => _matches;
        public IMatchesController matchesController => _matches;
        public ICurrencyProviderModel currencyProviderModel => _currencyProvider;
        public ICurrencyProviderController currencyProviderController => _currencyProvider;
        public IWalletModel walletModel => _wallet;
        public ILootboxesModel lootboxesModel => _lootboxeses;
        public ILootboxesController lootboxeseController => _lootboxeses;

        readonly CurrencyProvider _currencyProvider;
        readonly Matches _matches;
        readonly Wallet _wallet;
        readonly Lootboxeses _lootboxeses;

        public Features(FeaturesClientInitInfo featuresClientInitInfo, FeaturesServer featuresServer)
        {
            var currencyProvider = new CurrencyProvider(
                featuresClientInitInfo.currencyProvider,
                featuresServer.currencyProvider
            );

            var matches = new Matches(featuresClientInitInfo.matches, featuresServer.matches);
            var wallet = new Wallet(featuresClientInitInfo.wallet);
            var lootboxes = new Lootboxeses(featuresClientInitInfo.lootboxes, featuresServer.lootboxes);

            _currencyProvider = currencyProvider;
            _matches = matches;
            _wallet = wallet;
            _lootboxeses = lootboxes;
        }

        public FeaturesClient GenerateFeaturesClient()
        {
            return new FeaturesClient
            {
                matches = _matches,
                wallet = _wallet,
                lootboxes = _lootboxeses
            };
        }
    }
}
