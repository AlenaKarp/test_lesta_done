using UnityEngine;

namespace Client
{
    public class Ui : MonoBehaviour
    {
        Client _client;
        EntryUi _entryUi;
        MatchesUi _matchesUi;
        CurrencyProviderUi _currencyProviderUi;
        WalletUi _walletUi;
        LootboxesUi _lootboxesUi;
        bool _isInitialized;
        bool _isReady;

        void OnGUI()
        {
            if (!_isInitialized)
            {
                return;
            }

            GUILayout.BeginVertical();

            if (!_client.entryModel.serverConnected)
            {
                _entryUi.OnGUI();
            }
            else if (_isReady)
            {
                _walletUi.OnGUI();
                GUILayout.Space(10);

                _currencyProviderUi.OnGUI();
                GUILayout.Space(10);

                _matchesUi.OnGUI();

                _lootboxesUi.OnGUI();
            }
            else
            {
                GUILayout.Label("Waiting until client is ready");
            }

            GUILayout.EndVertical();
        }

        public void Init(Client client)
        {
            _client = client;
            _entryUi = new EntryUi(client.entryModel, client.entryController);

            _client.onClientIsReady += OnClientIsReady;
            _isInitialized = true;
        }

        void OnClientIsReady()
        {
            _client.onClientIsReady -= OnClientIsReady;

            Features features = _client.features;

            _matchesUi = new MatchesUi(features.matchesModel, features.matchesController, features.walletModel);

            _currencyProviderUi = new CurrencyProviderUi(
                features.currencyProviderModel,
                features.currencyProviderController
            );

            _walletUi = new WalletUi(features.walletModel);

            _lootboxesUi = new LootboxesUi(features.lootboxesModel, features.lootboxeseController);

            _isReady = true;
        }
    }
}
