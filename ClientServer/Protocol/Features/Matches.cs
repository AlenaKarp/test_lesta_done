namespace Common
{
    public class MatchesClientInitInfo
    {
        public int totalMatchesCount;
        public int winMatchesCount;
        public int matchEntryPrice;
    }

    public interface IMatchesServer
    {
        void PlayMatch();
    }

    public interface IMatchesClient
    {
        void MatchResult(bool isWin);
    }
}
