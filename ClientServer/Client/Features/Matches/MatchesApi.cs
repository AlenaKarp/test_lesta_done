namespace Client
{
    interface IMatchesModel
    {
        int totalMatchesCount { get; }
        int winMatchesCount { get; }
        int matchEntryPrice { get; }
    }

    interface IMatchesController
    {
        void PlayMatch();
    }
}
