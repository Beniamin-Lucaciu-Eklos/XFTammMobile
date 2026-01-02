using Terranova.CrossPlatform.Core.Abstractions;

namespace TammMobile.Core.Devices
{
    public enum LoadProfileStatusValue
    {
        Invalid,
        ClockAdjusted,
        Overflow,
        ClockSynchronization,
        ParametersChanged,
        LoadProfileReset,
        PowerUp,
        PowerDown,
    }

    public class LoadProfileStatusFlags : TrnEnumFlagsDictionary<LoadProfileStatusValue>
    {
        public bool NoIssues
        {
            get
            {
                foreach (var item in Flags)
                {
                    if (item.Value)
                        return false;
                }
                return true;
            }
        }

        public new LoadProfileStatusFlags Clone()
        {
            LoadProfileStatusFlags cloned = new LoadProfileStatusFlags();

            foreach (var item in Flags)
                cloned.SetFlag(item.Key, item.Value);

            return cloned;
        }
    }
}