namespace Common
{
    public class FeaturesClientInitInfo
    {
        public MatchesClientInitInfo matches;
        public CurrencyProviderClientInitInfo currencyProvider;
        public WalletClientInitInfo wallet;
        public LootboxesClientInitInfo lootboxes;
    }

    public class FeaturesClient
    {
        public IMatchesClient matches;
        public IWalletClient wallet;
        public ILootboxesClient lootboxes;
    }

    public class FeaturesServer
    {
        public IMatchesServer matches;
        public ICurrencyProviderServer currencyProvider;
        public ILootboxesServer lootboxes;
    }

    public interface IEntryServer
    {
        void Connect(string clientLoginToken, IEntryClient client);
        void ClientIsReady(FeaturesClient featuresClient);
    }

    public interface IEntryClient
    {
        void ServerConnected(FeaturesClientInitInfo featuresClientInitInfo, FeaturesServer featuresServer);
    }
}
