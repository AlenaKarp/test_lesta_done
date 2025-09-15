using Storage;

namespace Server
{
    public interface ILootboxesController
    {
        void AddLootbox(int winMatchesCount, WriteTransaction transaction);
    }
}
