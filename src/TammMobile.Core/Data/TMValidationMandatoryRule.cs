using System;
using Terranova.CrossPlatform.Mobile.Core.Data;

namespace TammMobile.Core.Data;

public class TMValidationMandatoryRule : TrnValidationRule
{
    public TMValidationMandatoryRule(string propertyName, Func<bool> rule)
        : this(propertyName, rule, null)
    {
    }

    public TMValidationMandatoryRule(string propertyName, Func<bool> rule, string msg)
        : this(propertyName, () => rule()
            ? new TMValidationResult(TrnValidationStatus.Ok, null)
            : new TMValidationResult(TrnValidationStatus.Mandatory, msg))
    {
    }

    public TMValidationMandatoryRule(string propertyName, Func<bool> rule, string msg, Func<bool> useAsWarning)
        : this(propertyName, () => rule()
            ? new TMValidationResult(TrnValidationStatus.Ok, null)
            : new TMValidationResult(TrnValidationStatus.Mandatory, msg, null, useAsWarning()))
    {
    }

    public TMValidationMandatoryRule(string propertyName, Func<TrnValidationResult> rule)
        : base(propertyName, rule)
    {
    }

    public override string ToString()
    {
        return $"{nameof(TMValidationMandatoryRule)}:{base.ToString()}";
}
}   
