namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public class TrnBoolOutcome
    {
        public bool Result { get; set; }

        public static implicit operator TrnBoolOutcome(bool value)
        {
            return new TrnBoolOutcome() { Result = value };
        }

        public static implicit operator bool(TrnBoolOutcome value)
        {
            return value?.Result ?? false;
        }
    }
}