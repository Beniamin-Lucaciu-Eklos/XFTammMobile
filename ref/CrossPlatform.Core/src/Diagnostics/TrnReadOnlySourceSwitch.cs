using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Terranova.CrossPlatform.Core.Diagnostics
{
    [ExcludeFromCodeCoverage]
    public class TrnReadOnlySourceSwitch : TrnSourceSwitch
    {
        private readonly SourceLevels _fixedSourceLevel;

        public TrnReadOnlySourceSwitch(string name, SourceLevels sourceLevel)
            : base(name)
        {
            _fixedSourceLevel = sourceLevel;
        }

        protected override void OnValueChanged()
        {
            base.OnValueChanged();

            Level = _fixedSourceLevel;
        }

        protected override void OnSwitchSettingChanged()
        {
            base.OnSwitchSettingChanged();

            Level = _fixedSourceLevel;
        }
    }
}
