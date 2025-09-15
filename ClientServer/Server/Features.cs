using Common;

namespace Server
{
    class Features
    {
        readonly Matches _matches;
        readonly CurrencyProvider _currencyProvider;
        readonly Wallet _wallet;
        readonly Lootboxes _lootboxes;

        public Features(Repository repository)
        {
            _wallet = new Wallet(repository);
            _lootboxes = new Lootboxes(repository, _wallet);
            _matches = new Matches(repository, _wallet, _lootboxes);
            _currencyProvider = new CurrencyProvider(_wallet);
        }

        public void SetClient(FeaturesClient client)
        {
            _wallet.SetClient(client.wallet);
            _matches.SetClient(client.matches);
            _lootboxes.SetClient(client.lootboxes);
        }

        public FeaturesClientInitInfo GenerateClientInitInfo()
        {
            return new FeaturesClientInitInfo
            {
                matches = _matches.GenerateClientInitInfo(),
                currencyProvider = _currencyProvider.GenerateClientInitInfo(),
                wallet = _wallet.GenerateClientInitInfo(),
                lootboxes = _lootboxes.GenerateClientInitInfo()
            };
        }

        public FeaturesServer GenerateFeaturesServer()
        {
            return new FeaturesServer
            {
                matches = _matches,
                currencyProvider = _currencyProvider,
                lootboxes = _lootboxes,
            };
        }
    }
}
