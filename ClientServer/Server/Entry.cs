using System;
using Common;

namespace Server
{
    [Serializable]
    class EntryContext
    {
        public string clientLoginToken;
    }

    class Entry : IEntryServer
    {
        public Action onClientConnected;
        public Action<FeaturesClient> onClientIsReady;

        readonly Repository _repository;
        IEntryClient _client;
        bool _clientConnected;

        public Entry(Repository repository)
        {
            _repository = repository;
        }

        public void Connect(string clientLoginToken, IEntryClient client)
        {
            if (_clientConnected)
            {
                throw new Exception("Connection has already been established");
            }

            if (string.IsNullOrEmpty(clientLoginToken))
            {
                throw new Exception("Empty client login token");
            }

            EntryContext entryContext = _repository.entry.Read();

            if (entryContext != null
             && entryContext.clientLoginToken != clientLoginToken)
            {
                Storage.ValuesCleaner.ClearAll(_repository);
                entryContext = null;
            }

            if (entryContext == null)
            {
                _repository.entry.Write(
                    new EntryContext
                    {
                        clientLoginToken = clientLoginToken
                    }
                );
            }

            _client = client;

            _clientConnected = true;
            onClientConnected?.Invoke();
        }

        public void ClientIsReady(FeaturesClient featuresClient)
        {
            if (!_clientConnected)
            {
                throw new Exception("Connection has not been established yet");
            }

            onClientIsReady?.Invoke(featuresClient);
        }

        public void SendServerConnected(FeaturesClientInitInfo featuresClientInitInfo, FeaturesServer featuresServer)
        {
            _client.ServerConnected(featuresClientInitInfo, featuresServer);
        }
    }
}
