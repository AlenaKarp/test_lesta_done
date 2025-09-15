using Storage;

namespace Server
{
    class Repository
    {
        const string Storage = "server";

        public readonly Value<EntryContext> entry = new(Storage, "entry");
        public readonly Value<WalletContext> wallet = new(Storage, "wallet");
        public readonly Value<MatchesContext> matches = new(Storage, "matches");
        public readonly Value<LootboxesContext> lootboxes = new(Storage, "lootboxes");
    }
}
