using System;
using System.ServiceModel.Configuration;

namespace BEATWSSecure.Diagnostic
{
    public class DiagnosticBehaviorExtensionElement : BehaviorExtensionElement
    {
        public override Type BehaviorType
        {
            get { return typeof(DiagnosticBehavior); }
        }

        protected override object CreateBehavior()
        {
            return new DiagnosticBehavior();
        }
    }
}
