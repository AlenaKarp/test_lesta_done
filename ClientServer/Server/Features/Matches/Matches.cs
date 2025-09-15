using System;
using Common;
using Storage;

namespace Server
{
    static class MatchesSettings
    {
        public const int MatchEntryPrice = 15;
    }

    [Serializable]
    class MatchesContext
    {
        public int totalMatchesCount;
        public int winMatchesCount;
    }

    class Matches : IMatchesServer
    {
        readonly Repository _repository;
        readonly IWalletController _wallet;
        readonly ILootboxesController _lootboxes;
        readonly MatchesContext _context;
        IMatchesClient _client;

        public Matches(Repository repository, IWalletController wallet, ILootboxesController lootboxes)
        {
            _repository = repository;
            _wallet = wallet;
            _lootboxes = lootboxes;

            _context = _repository.matches.Read() ?? new MatchesContext();
        }

        public void PlayMatch()
        {
            var transaction = new WriteTransaction();

            bool isWin = UnityEngine.Random.value > 0.5f;
            _context.totalMatchesCount++;

            if (isWin)
            {
                _context.winMatchesCount++;
            }

            _repository.matches.Write(_context, transaction);

            if (isWin)
            {
                _wallet.EarnCurrency(MatchesSettings.MatchEntryPrice, transaction);
                _lootboxes.AddLootbox(_context.winMatchesCount, transaction);

            }
            else
            {
                _wallet.SpendCurrency(MatchesSettings.MatchEntryPrice, transaction);
            }

            transaction.Write();

            _client.MatchResult(isWin);
        }

        public MatchesClientInitInfo GenerateClientInitInfo()
        {
            return new MatchesClientInitInfo
            {
                totalMatchesCount = _context.totalMatchesCount,
                winMatchesCount = _context.winMatchesCount,
                matchEntryPrice = MatchesSettings.MatchEntryPrice
            };
        }

        public void SetClient(IMatchesClient client)
        {
            _client = client;
        }
    }
}
