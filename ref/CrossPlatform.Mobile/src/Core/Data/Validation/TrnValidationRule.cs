using System;

namespace Terranova.CrossPlatform.Mobile.Core.Data
{
    public class TrnValidationRule
    {
        private readonly Func<TrnValidationResult> _rule;

        public TrnValidationRule(string propertyName, Func<TrnValidationResult> rule)
        {
            PropertyName = propertyName ?? throw new ArgumentNullException(nameof(propertyName));
            _rule = rule ?? throw new ArgumentNullException(nameof(rule));
        }

        public string PropertyName { get; }

        public TrnValidationResult Apply() => _rule();

        public override string ToString()
        {
            return $"Rule on {PropertyName}";
        }
    }
}