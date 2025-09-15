using UnityEngine;

namespace Client
{
    class EntryUi
    {
        readonly IEntryModel _model;
        readonly IEntryController _controller;

        public EntryUi(IEntryModel model, IEntryController controller)
        {
            _model = model;
            _controller = controller;
        }

        public void OnGUI()
        {
            if (!_model.accountCreated)
            {
                if (GUILayout.Button("Create Account", GUILayout.Width(150), GUILayout.Height(50)))
                {
                    _controller.CreateAccount();
                }
            }
            else
            {
                if (GUILayout.Button("Connect to Server", GUILayout.Width(150), GUILayout.Height(50)))
                {
                    _controller.Connect();
                }

                if (GUILayout.Button("Delete Account", GUILayout.Width(150), GUILayout.Height(50)))
                {
                    _controller.DeleteAccount();
                }
            }
        }
    }
}
