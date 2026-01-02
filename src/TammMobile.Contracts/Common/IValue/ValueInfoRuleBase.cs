using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using TammMobile.Contracts.IValue;
using TammMobile.Common.Extensions;
using TammMobile.Core;

namespace TammMobile.Common.IValue
{
    public abstract class ValueInfoRuleBase<TProperty> : IValueInfoRule<TProperty>
        where TProperty : IValueInfo
    {
        protected readonly List<ValueInfoRuleCondition> _errorConditions = new List<ValueInfoRuleCondition>();
        protected readonly List<ValueInfoRuleCondition> _exceptConditions = new List<ValueInfoRuleCondition>();

        private readonly Func<TProperty> _getPropertyValue;
        private Func<string> _getBrokenDescription;
        //private Action<IValueInfoBehavior> _onBehavior;
        //protected Func<IValueInfoBehavior> _getRefreshedBehavior;
        private bool _wasValidationDelayed;

        public ValueInfoRuleBase(Expression<Func<TProperty>> property)
        {
            _getPropertyValue = property.Compile();
            PropertyName = _getPropertyValue().PropertyName;

            //_onBehavior = new Action<IValueInfoBehavior>(x => { });
            //_getRefreshedBehavior = new Func<IValueInfoBehavior>(() => GetBehavior(_onBehavior));
            _getBrokenDescription = new Func<string>(() => null);

            LastResults = ValueInfoValidationResult.Success;
        }

        public TProperty PropertyValue { get { return _getPropertyValue(); } }

        IValueInfo IValueInfoRule.PropertyValue { get { return this.PropertyValue; } }

        public string PropertyName { get; private set; }

        //public IValueInfoBehavior Behavior { get { return _getRefreshedBehavior(); } }

        //IValueInfoBehavior IValueInfoRule.Behavior { get { return this.Behavior; } }

        public virtual string BrokenDescription { get { return _getBrokenDescription(); } }

        public bool IsDelayedValidation { get; protected set; }

        public bool IsWarning { get; private set; }

        public ValueInfoValidationResult LastResults { get; protected set; }

        public virtual ValueInfoValidationResult Validate()
        {
            LastResults = ValueInfoValidationResult.Success;

            if (PropertyValue.ValidationEnabled)
            {
                if (IsDelayedValidation && !_wasValidationDelayed)
                {
                    _wasValidationDelayed = true;
                }
                else
                {
                    if (!_exceptConditions.Any(x => x.Satisfied))
                    {
                        if (_errorConditions.Any(x => x.Satisfied))
                        {
                            LastResults = !IsWarning ? ValueInfoValidationResult.Critical : ValueInfoValidationResult.Warning;
                        }
                    }
                }
            }

            return LastResults;
        }

        public IValueInfoRule UseDelayedValidation(bool value) { this.IsDelayedValidation = value; return this; }

        public IValueInfoRule UseBrokenDescription(string brokenDescription) { return this.UseBrokenDescription(() => brokenDescription); }

        public IValueInfoRule UseBrokenDescription(Func<string> brokenDescription) { _getBrokenDescription = brokenDescription; return this; }

        public IValueInfoRule UseAsWarning() { this.IsWarning = true; return this; }

        public IValueInfoRule UseAsWarningIf(bool condition) { this.IsWarning = condition; return this; }

        public IValueInfoRule When(Func<bool> criteria) { _errorConditions.Add(new ValueInfoRuleCondition(criteria, false)); return this; }

        public IValueInfoRule WhenNot(Func<bool> criteria) { _errorConditions.Add(new ValueInfoRuleCondition(criteria, true)); return this; }

        public IValueInfoRule WhenIsNullOrWhiteSpace() { _errorConditions.Add(new ValueInfoRuleCondition(this.PropertyValue.Value.IsNullOrWhiteSpace, false)); return this; }

        public IValueInfoRule ExceptWhen(Func<bool> criteria) { _exceptConditions.Add(new ValueInfoRuleCondition(criteria, false)); return this; }

        public IValueInfoRule ExceptWhenNot(Func<bool> criteria) { _exceptConditions.Add(new ValueInfoRuleCondition(criteria, true)); return this; }

        //public IValueInfoRule OnBehavior(Action<IValueInfoBehavior> onBehavior)
        //{
        //    _onBehavior = onBehavior ?? new Action<IValueInfoBehavior>(x => { });
        //    return this;
        //}

        //private IValueInfoBehavior GetBehavior(Action<IValueInfoBehavior> onBehavior)
        //{
        //    IValueInfoBehavior behavior = this.PropertyValue.Behavior;
        //    behavior.Clear();
        //    behavior.ErrorMessage = this.BrokenDescription;
        //    onBehavior(behavior);
        //    return behavior;
        //}

        public override string ToString()
        {
            return string.Format("Rule for: {0}, Early: {1} Value: {2}, ValidationResults : {3}, BrokenDescription: {4}",
                                    PropertyName, IsDelayedValidation, PropertyValue.Value, PropertyValue.ValidationResults, this.BrokenDescription);
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }
    }
}
