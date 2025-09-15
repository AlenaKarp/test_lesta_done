using System;
using Common;

namespace Client
{
    [Serializable]
    class EntryContext
    {
        public string loginToken;
    }

    class Entry
        : IEntryClient,
          IEntryModel,
          IEntryController
    {
        public event Action<FeaturesClientInitInfo, FeaturesServer> onServerConnected;

        public bool accountCreated => !string.IsNullOrEmpty(_loginToken);
        public bool serverConnected => _serverConnected;

        readonly Repository _repository;
        readonly IEntryServer _server;
        string _loginToken;
        bool _serverConnected;

        public Entry(Repository repository, IEntryServer server)
        {
            EntryContext entryContext = repository.entry.Read();
            _loginToken = entryContext?.loginToken;

            _repository = repository;
            _server = server;
        }

        public void ServerConnected(FeaturesClientInitInfo featuresClientInitInfo, FeaturesServer featuresServer)
        {
            _serverConnected = true;
            onServerConnected?.Invoke(featuresClientInitInfo, featuresServer);
        }

        public void CreateAccount()
        {
            if (!string.IsNullOrEmpty(_loginToken))
            {
                throw new Exception("Login token is not empty");
            }

            _loginToken = Guid
               .NewGuid()
               .ToString();

            _repository.entry.Write(
                new EntryContext
                {
                    loginToken = _loginToken
                }
            );
        }

        public void DeleteAccount()
        {
            if (string.IsNullOrEmpty(_loginToken))
            {
                throw new Exception("Login token is empty for deleting account");
            }

            _loginToken = null;
            _repository.entry.Remove();
        }

        public void Connect()
        {
            if (_serverConnected)
            {
                throw new Exception("Connection has already been established");
            }

            if (string.IsNullOrEmpty(_loginToken))
            {
                throw new Exception("Login token is empty for connect");
            }

            _server.Connect(_loginToken, this);
        }

        public void SendClientIsReady(FeaturesClient featuresClient)
        {
            _server.ClientIsReady(featuresClient);
        }
    }
}
