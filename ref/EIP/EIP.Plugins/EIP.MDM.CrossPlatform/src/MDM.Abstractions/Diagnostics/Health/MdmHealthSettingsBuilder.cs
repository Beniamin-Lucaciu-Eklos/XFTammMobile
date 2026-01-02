using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmHealthSettingsBuilder : TrnHealthSettingsBuilder<MdmHealthSettings, MdmHealthSettingsBuilder>
    {
        public MdmHealthSettingsBuilder(MdmHealthSettings settings)
            : base(settings)
        {
        }

        public override MdmHealthSettingsBuilder Acquire(MdmHealthSettings entity)
        {
            if (entity != null && entity != Value)
            {
                base.Acquire(entity);

                Value.StartValidityDate = entity.StartValidityDate;
                Value.TaskDelayThresholdDeltaSec = entity.TaskDelayThresholdDeltaSec;
            }

            return this;
        }

        public override MdmHealthSettingsBuilder ResetToDefaults()
        {
            base.ResetToDefaults();

            Value.StartValidityDate = DateTime.MinValue;
            Value.TaskDelayThresholdDeltaSec = MdmHealthSettings.DefaultTaskDelayThresholdDeltaSec;

            return this;
        }

        public override MdmHealthSettings Build()
        {
            return base.Build();
        }

        public virtual MdmHealthSettingsBuilder StartValidityDate(DateTime value)
        {
            Value.StartValidityDate = value;
            return this;
        }

        public virtual MdmHealthSettingsBuilder TaskDelayThresholdDelta(int value)
        {
            Value.TaskDelayThresholdDeltaSec = value;
            return this;
        }
    }
}
