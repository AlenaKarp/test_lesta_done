using Common;
using UnityEngine;

namespace Client
{
    class LootboxesUi
    {
        readonly ILootboxesModel _model;
        readonly ILootboxesController _controller;

        public LootboxesUi(ILootboxesModel model, ILootboxesController controller)
        {
            _model = model;
            _controller = controller;
        }

        public void OnGUI()
        {
            GUILayout.BeginHorizontal();

            for (int i = 0; i < _model.slots.Length; i++)
            {
                switch (_model.slots[i].state)
                {
                    case Lootboxeses.SlotState.ReadyToUnlock:
                        CreateReadyToUnlockSlot(i, _model.slots[i].type);
                        break;

                    case Lootboxeses.SlotState.InProgress:
                        CreateInProgressSlot(_model.slots[i].type);
                        break;

                    case Lootboxeses.SlotState.None:
                    default:
                        CreateEmptySlot();
                        break;
                }
            }

            GUILayout.EndHorizontal();
        }

        private void CreateReadyToUnlockSlot(int slotIndex, LootboxType type)
        {
            if (GUILayout.Button(
                    $"{type.ToString()} can be unlock!",
                    GetOptions()
                ))
            {
                _controller.OpenLootbox(slotIndex);
            }
        }

        private void CreateEmptySlot()
        {
            GUILayout.Box("Empty", GetOptions());
        }

        private void CreateInProgressSlot(LootboxType type)
        {
            GUILayout.Box($"{type.ToString()} in progress", GetOptions());
        }

        private GUILayoutOption[] GetOptions()
        {
            return new[]
            {
                GUILayout.Width(150),
                GUILayout.Height(50),
            };
        }
    }
}
