using Storage;

namespace Client
{
    class Repository
    {
        const string Storage = "client";

        public readonly Value<EntryContext> entry = new(Storage, "entry");
    }
}
