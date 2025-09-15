using System;
using Common;

namespace Client
{
    public class Client
    {
        internal event Action onClientIsReady;

        internal Features features => _features;
        internal IEntryModel entryModel => _entry;
        internal IEntryController entryController => _entry;

        readonly Entry _entry;
        Features _features;

        public Client(IEntryServer entryServer)
        {
            var repository = new Repository();
            var entry = new Entry(repository, entryServer);

            _entry = entry;

            entry.onServerConnected += OnServerConnected;
        }

        void OnServerConnected(FeaturesClientInitInfo featuresClientInitInfo, FeaturesServer featuresServer)
        {
            var features = new Features(featuresClientInitInfo, featuresServer);

            FeaturesClient featuresClient = features.GenerateFeaturesClient();
            _entry.SendClientIsReady(featuresClient);

            _features = features;

            onClientIsReady?.Invoke();
        }
    }
}
