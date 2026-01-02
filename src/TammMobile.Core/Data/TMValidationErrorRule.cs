using System;
using Terranova.CrossPlatform.Mobile.Core.Data;

namespace TammMobile.Core.Data;

public class TMValidationErrorRule : TrnValidationRule
{
    public TMValidationErrorRule(string propertyName, Func<bool> rule)
        : this(propertyName, rule, null)
    {
    }

    public TMValidationErrorRule(string propertyName, Func<bool> rule, string msg)
        : this(propertyName, () => rule()
            ? new TMValidationResult(TrnValidationStatus.Ok, null)
            : new TMValidationResult(TrnValidationStatus.Error, msg))
    {
    }

    public TMValidationErrorRule(string propertyName, Func<bool> rule, string msg, Func<bool> useAsWarning)
        : this(propertyName, () => rule()
            ? new TMValidationResult(TrnValidationStatus.Ok, null)
            : new TMValidationResult(TrnValidationStatus.Error, msg, null, useAsWarning()))
    {
    }

    public TMValidationErrorRule(string propertyName, Func<TrnValidationResult> rule)
        : base(propertyName, rule)
    {
    }
}
