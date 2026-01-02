using TammMobile.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using TammMobile.Contracts.IValue;
using TammMobile.Core;

namespace TammMobile.Common.IValue
{
    public abstract class ValidationContextBase : ValueInfoNotifierBase, IValueInfoValidationContext
    {
        public ValidationContextBase(string propertyName)
            : base(propertyName)
        {
        }

        private readonly List<IValueInfoRule> _rules = new List<IValueInfoRule>();

        public bool IsValid
        {
            get { return Validate().ValidationResults != ValueInfoValidationResult.Critical; }
        }

        public virtual IValueInfoValidationStatus Validate()
        {
            List<IValueInfoRule> allRules = this.OrderByWarning();

            List<IValueInfoRule> brokenRules = Validate(allRules);

            var brokenRulesPerProperty = brokenRules.GroupBy(x => x.PropertyName);
            foreach (var rules in brokenRulesPerProperty)
            {
                IValueInfoRule firstBrokenPerProperty = rules.FirstOrDefault();
                if (firstBrokenPerProperty != null)
                {
                    firstBrokenPerProperty.PropertyValue.SetValuesFromRule(firstBrokenPerProperty);
                }
            }

            var rulesPerProperty = allRules.GroupBy(x => x.PropertyName);
            foreach (var rules in rulesPerProperty)
            {
                IValueInfoRule firstRulePerProperty = rules.FirstOrDefault();

                if (firstRulePerProperty != null && !brokenRules.Any(x => x.PropertyName == firstRulePerProperty.PropertyName))
                    firstRulePerProperty.PropertyValue.SetValuesFromRule(firstRulePerProperty);
            }

            IValueInfoValidationStatus status;
            IValueInfoRule firstBroken = brokenRules.FirstOrDefault();
            if (firstBroken != null)
                status = firstBroken.PropertyValue;
            else
            {
                status = new SuccessfullValidationStatus();
            }

            return status;
        }

        public virtual void Validate(string propertyName, IValueInfoValidationStatus status)
        {
            propertyName = propertyName.CleanString();

            IEnumerable<IValueInfoRule> propertyRules = this.OrderByWarning().Where(x => x.PropertyName == propertyName);

            IValueInfoRule firstBrokenRule = Validate(propertyRules).FirstOrDefault();
            status.SetValuesFromRule(firstBrokenRule);
        }

        private List<IValueInfoRule> Validate(IEnumerable<IValueInfoRule> rules)
        {
            List<IValueInfoRule> broken = new List<IValueInfoRule>();

            foreach (IValueInfoRule rule in rules)
            {
                try
                {
                    ValueInfoValidationResult ruleResults = rule.Validate();

                    if (ruleResults != ValueInfoValidationResult.Success)
                    {
                        broken.Add(rule);
                    }
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }

            return broken;
        }

        public ValueInfoValidationResult GetLastValidationResults()
        {
            IValueInfoRule firstBroken = this.OrderByWarning().Where(x => x.LastResults != ValueInfoValidationResult.Success).FirstOrDefault();
            ValueInfoValidationResult results = firstBroken != null ? firstBroken.LastResults : ValueInfoValidationResult.Success;
            return results;
        }

        public IValueInfoRule GetFirstBrokenRule()
        {
            IValueInfoRule firstBrokenRule = this.OrderByWarning().Where(x => x.LastResults != ValueInfoValidationResult.Success).FirstOrDefault();
            return firstBrokenRule;
        }

        public virtual IValueInfoRule<TProperty> AddValidationFor<TProperty>(Expression<Func<TProperty>> property)
            where TProperty : IValueInfo
        {
            IValueInfo valueInfo = property.Compile()();
            string propertyName = valueInfo.PropertyName;

            SimpleValueInfoRule<TProperty> rule = new SimpleValueInfoRule<TProperty>(property);
            AddRule(valueInfo, rule);
            return rule;
        }

        protected IValueInfoRule<TProperty> AddRule<TProperty>(IValueInfo valueInfo, IValueInfoRule<TProperty> rule)
            where TProperty : IValueInfo
        {
            _rules.Add(rule);
            return rule;
        }

        private List<IValueInfoRule> OrderByWarning()
        {
            return _rules.OrderBy(x => x.IsWarning).ToList();
        }
    }
}
