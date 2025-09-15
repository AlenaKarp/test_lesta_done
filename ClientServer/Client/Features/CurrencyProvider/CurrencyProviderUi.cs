using UnityEngine;

namespace Client
{
    class CurrencyProviderUi
    {
        readonly ICurrencyProviderModel _model;
        readonly ICurrencyProviderController _controller;

        public CurrencyProviderUi(ICurrencyProviderModel model, ICurrencyProviderController controller)
        {
            _model = model;
            _controller = controller;
        }

        public void OnGUI()
        {
            GUILayout.BeginHorizontal();

            for (int i = 0; i < _model.currencySlotsCount; i++)
            {
                if (GUILayout.Button(
                    $"+{_model.GetCurrencySlotAmount(i)}$",
                    GUILayout.Width(150),
                    GUILayout.Height(50)
                ))
                {
                    _controller.BuyCurrencySlot(i);
                }
            }

            GUILayout.EndHorizontal();
        }
    }
}
