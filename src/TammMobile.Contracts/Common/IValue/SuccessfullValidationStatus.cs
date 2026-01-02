using TammMobile.Contracts;
using TammMobile.Contracts.IValue;
using System.ComponentModel;
using TammMobile.Core;

namespace TammMobile.Common.IValue
{
    public class SuccessfullValidationStatus : IValueInfoValidationStatus
    {
        public event PropertyChangedEventHandler PropertyChanged = delegate { };

        public SuccessfullValidationStatus()
        {
            IsValid = true;
            ValidationResults = ValueInfoValidationResult.Success;
            IsExpected = true;
        }

        public void SetValuesFromRule(IValueInfoRule rule)
        {
            BrokenDescription = rule.BrokenDescription;
            ValidationResults = rule.LastResults;
        }

        public string BrokenDescription { get; set; }

        public ValueException ValueException { get; set; }

        public bool IsValid { get; private set; }

        public bool IsExpected { get; set; }

        public bool IsValidAndExpected { get { return IsValid && IsExpected; } }

        public ValueInfoValidationResult ValidationResults { get; private set; }
    }
}