using Common;

namespace Server
{
    public class Server
    {
        public IEntryServer entry => _entry;

        readonly Repository _repository;
        readonly Entry _entry;
        Features _features;

        public Server()
        {
            var repository = new Repository();
            var entry = new Entry(repository);

            _repository = repository;
            _entry = entry;

            entry.onClientConnected += OnClientConnected;
            entry.onClientIsReady += OnClientIsReady;
        }

        void OnClientConnected()
        {
            _features = new Features(_repository);
            _entry.SendServerConnected(_features.GenerateClientInitInfo(), _features.GenerateFeaturesServer());
        }

        void OnClientIsReady(FeaturesClient featuresClient)
        {
            _features.SetClient(featuresClient);
        }
    }
}
