using System;
using System.Threading.Tasks;
using Terranova.CrossPlatform.Core.Abstractions.Data;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.CrossPlatform.Core.Abstractions.Tap
{
    public class TrnDelayTask : TrnTask<TrnBoolOutcome>
    {
        private int _secondsDuration;

        public TrnDelayTask(string title, string progressDescription, int secondsDuration, ITrnLogger logger)
            : base(title, logger)
        {
            _secondsDuration = secondsDuration;
            Description = progressDescription;
        }

        protected override async Task<TrnTaskOutcome<TrnBoolOutcome>> DoWorkAsync()
        {
            TrnTaskOutcome<TrnBoolOutcome> result;
            try
            {
                await Task.Delay(_secondsDuration).ConfigureAwait(false);
                result = new TrnTaskOutcome<TrnBoolOutcome>(true);
            }
            catch (Exception ex)
            {
                result = new TrnTaskOutcome<TrnBoolOutcome>(ex);
            }

            return result;
        }
    }
}