using System;
using System.Timers;

namespace Server
{
    class LootboxesTimer
    {
        static Timer _timer;

        readonly Action<LootboxesTimer> _refreshSlots;

        public LootboxesTimer(Action<LootboxesTimer> refreshSlots, double secondsToUnlock)
        {
            this._refreshSlots = refreshSlots;

            StartTimer(secondsToUnlock);
        }

        private void StartTimer(double secondsToUnlock)
        {
            _timer = new Timer(secondsToUnlock); ;

            _timer.Elapsed += OnTimeEvent;
            _timer.Enabled = true;
        }

        private void OnTimeEvent(object source, ElapsedEventArgs e)
        {
            _refreshSlots(this);
        }
    }
}
