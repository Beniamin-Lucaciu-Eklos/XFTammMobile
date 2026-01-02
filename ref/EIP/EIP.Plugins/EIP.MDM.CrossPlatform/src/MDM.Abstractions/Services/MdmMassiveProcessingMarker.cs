using System;
using System.Collections.Concurrent;
using Terranova.CrossPlatform.Core.Abstractions;
using static System.FormattableString;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Services
{
    public interface IMdmMassiveProcessingMarker
    {
        string GetNext();
        string GetNextCleanup();

        long GetNextNumeric();
        long GetNextNumericCleanup();

        int MinValue { get; }
        int MaxValue { get; }
        int CleanupHours { get; }
    }

    public class MdmMassiveProcessingMarker : IMdmMassiveProcessingMarker
    {
        private readonly ConcurrentStack<int> _msecs = new ConcurrentStack<int>();
        private readonly object _lock = new object();

        public MdmMassiveProcessingMarker(MdmMassiveProcessingMarkerSettings settings)
        {
            MinValue = settings.MinValue;
            MaxValue = settings.MaxValue;
            CleanupHours = settings.CleanupHours;
        }

        protected virtual int GetNextRandomMSecs()
        {
            lock (_lock)
            {
                if (_msecs.TryPop(out int msecs))
                {
                    return msecs;
                }

                _msecs.PushRange(TrnRandom.NextRange(MinValue, MaxValue).ToArray());

                return GetNextRandomMSecs();
            }
        }

        public string GetNext()
        {
            string marker = Invariant($"{DateTime.Now:yyyyMMddHHmmss}{GetNextRandomMSecs():000}");
            return marker;
        }

        public string GetNextCleanup()
        {
            string cleanupTag = Invariant($"{DateTime.Now.AddHours(-CleanupHours):yyyyMMddHHmmssfff}");
            return cleanupTag;
        }

        public long GetNextNumeric()
        {
            string marker = Invariant($"{DateTime.Now:yyMMddHHmmss}{GetNextRandomMSecs():000}");
            return long.Parse(marker);
        }

        public long GetNextNumericCleanup()
        {
            string cleanupTag = Invariant($"{DateTime.Now.AddHours(-CleanupHours):yyMMddHHmmssfff}");
            return long.Parse(cleanupTag);
        }

        public int MinValue { get; private set; }

        public int MaxValue { get; private set; }

        public int CleanupHours { get; private set; }
    }
}
