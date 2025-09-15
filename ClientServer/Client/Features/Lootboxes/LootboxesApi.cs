namespace Client
{
    interface ILootboxesModel
    {
        Lootboxeses.Slot[] slots { get; }
    }

    interface ILootboxesController
    {
        void OpenLootbox(int slotIndex);
    }
}
