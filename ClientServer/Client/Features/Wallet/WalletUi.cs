using UnityEngine;

namespace Client
{
    class WalletUi
    {
        readonly IWalletModel _model;

        public WalletUi(IWalletModel model)
        {
            _model = model;
        }

        public void OnGUI()
        {
            GUILayout.Label($"$: {_model.currencyAmount}");
        }
    }
}
