using UnityEngine;

namespace Client
{
    class MatchesUi
    {
        readonly IMatchesModel _model;
        readonly IMatchesController _controller;
        readonly IWalletModel _walletModel;

        public MatchesUi(IMatchesModel model, IMatchesController controller, IWalletModel walletModel)
        {
            _model = model;
            _controller = controller;
            _walletModel = walletModel;
        }

        public void OnGUI()
        {
            GUILayout.Label($"Matches won: {_model.winMatchesCount} / {_model.totalMatchesCount}");

            int matchEntryPrice = _model.matchEntryPrice;

            if (_walletModel.currencyAmount >= matchEntryPrice)
            {
                if (GUILayout.Button($"PlayMatch (-{matchEntryPrice}$)", GUILayout.Width(150), GUILayout.Height(50)))
                {
                    _controller.PlayMatch();
                }
            }
            else
            {
                GUILayout.Label($"Not enough $ to play matches. You need at least {matchEntryPrice}$");
            }
        }
    }
}
