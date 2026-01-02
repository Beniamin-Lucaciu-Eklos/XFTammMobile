using System;
using Terranova.CrossPlatform.Mobile.Core.Data;

namespace Terranova.CrossPlatform.Mobile.Template.Data
{
    public class TemplateValidationMandatoryRule : TrnValidationRule
    {
        public TemplateValidationMandatoryRule(string propertyName, Func<bool> rule)
            : this(propertyName, rule, null)
        {
        }

        public TemplateValidationMandatoryRule(string propertyName, Func<bool> rule, string msg)
            : this(propertyName, () => rule()
                ? new TemplateValidationResult(TrnValidationStatus.Ok, null)
                : new TemplateValidationResult(TrnValidationStatus.Mandatory, msg))
        {
        }

        public TemplateValidationMandatoryRule(string propertyName, Func<TrnValidationResult> rule)
            : base(propertyName, rule)
        {
        }
    }
}
