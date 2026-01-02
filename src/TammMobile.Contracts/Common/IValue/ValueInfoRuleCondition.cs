using System;

namespace TammMobile.Common.IValue
{
    public class ValueInfoRuleCondition
    {
        private Func<bool> _criteria;
        private bool _inverted;

        public ValueInfoRuleCondition(Func<bool> criteria, bool inverted)
        {
            _criteria = criteria;
            _inverted = inverted;
        }

        public bool Satisfied { get { return !_inverted ? _criteria() : !_criteria(); } }
    }
}
