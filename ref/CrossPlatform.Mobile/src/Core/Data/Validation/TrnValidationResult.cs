using Terranova.CrossPlatform.Core.Abstractions;

namespace Terranova.CrossPlatform.Mobile.Core.Data
{
    public abstract class TrnValidationResult
    {
        public virtual TrnValidationStatus Status { get; set; }
        public virtual string Message { get; set; }
        public virtual string Label { get; set; }
        public virtual bool UseAsWarning { get; set; }

        public override string ToString()
        {
            return new TrnStringBuilder()
                    .AddIf(Label)
                    .Add(Message)
                    .Add(nameof(UseAsWarning), UseAsWarning);
        }
    }
}
