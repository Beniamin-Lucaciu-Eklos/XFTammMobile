using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace TammMobile.Contracts.Devices
{
    public enum LoadProfileStatusValues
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

    public class LoadProfileStatusFlags : FlagsDictionary<LoadProfileStatusValues>
    {
        public bool NoIssues
        {
            get
            {
                foreach (var item in this)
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

            foreach (var item in this)
                cloned.SetFlag(item.Key, item.Value);

            return cloned;
        }
    }
}