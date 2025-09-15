using Common;

namespace Client
{
    class Matches
        : IMatchesClient,
          IMatchesModel,
          IMatchesController
    {
        public int totalMatchesCount => _totalMatchesCount;
        public int winMatchesCount => _winMatchesCount;
        public int matchEntryPrice => _matchEntryPrice;

        readonly IMatchesServer _server;
        readonly int _matchEntryPrice;
        int _totalMatchesCount;
        int _winMatchesCount;

        public Matches(MatchesClientInitInfo clientInitInfo, IMatchesServer server)
        {
            _server = server;
            _totalMatchesCount = clientInitInfo.totalMatchesCount;
            _winMatchesCount = clientInitInfo.winMatchesCount;
            _matchEntryPrice = clientInitInfo.matchEntryPrice;
        }

        public void MatchResult(bool isWin)
        {
            _totalMatchesCount++;

            if (isWin)
            {
                _winMatchesCount++;
            }
        }

        public void PlayMatch()
        {
            // We have no check for sufficient currency here because there is appropriate check at the server side
            // That's why this check was moved to the Ui layer at the client side
            _server.PlayMatch();
        }
    }
}
