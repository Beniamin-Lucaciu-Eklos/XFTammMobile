using TammMobile.Contracts.IValue;
using System;
using System.Linq.Expressions;
using TammMobile.Core;

namespace TammMobile.Common.IValue
{
    public class SimpleValueInfoRule<TProperty> : ValueInfoRuleBase<TProperty>
        where TProperty : IValueInfo
    {
        public SimpleValueInfoRule(Expression<Func<TProperty>> property)
            : base(property)
        {
        }
    }
}
