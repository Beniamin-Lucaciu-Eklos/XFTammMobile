using System;
using System.Diagnostics.CodeAnalysis;
using Terranova.CrossPlatform.Core.Diagnostics;

namespace Terranova.EIP.Plugin.MDM.Abstractions.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class MdmTracesSettingsBuilder : TrnTracesSettingsBuilder<MdmTracesSettings, MdmTracesSettingsBuilder>
    {
        public MdmTracesSettingsBuilder(MdmTracesSettings settings)
            : base(settings)
        {
        }

        public override MdmTracesSettingsBuilder Acquire(MdmTracesSettings entity)
        {
            if (entity != null && entity != Value)
            {
                base.Acquire(entity);

                Value.StartValidityDate = entity.StartValidityDate;
            }

            return this;
        }

        public override MdmTracesSettingsBuilder ResetToDefaults()
        {
            base.ResetToDefaults();

            Value.StartValidityDate = DateTime.MinValue;

            return this;
        }

        public override MdmTracesSettings Build()
        {
            return base.Build();
        }

        public virtual MdmTracesSettingsBuilder StartValidityDate(DateTime value)
        {
            Value.StartValidityDate = value;
            return this;
        }
    }
}
