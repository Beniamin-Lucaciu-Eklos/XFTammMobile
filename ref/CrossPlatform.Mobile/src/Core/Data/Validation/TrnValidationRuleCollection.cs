using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Mobile.Core.Data
{
    public sealed class TrnValidationRuleCollection : Collection<TrnValidationRule>
    {
        public IEnumerable<TrnValidationResult> Apply(string propertyName)
        {
            IEnumerable<TrnValidationRule> rulesToValidate = this;

            if (!propertyName.IsNullOrEmpty())
                rulesToValidate = rulesToValidate.Where(rule => rule.PropertyName.Equals(propertyName));

            return rulesToValidate.Select(rule => rule.Apply()).Where(res => res is not null).ToList();
        }
    }
}
