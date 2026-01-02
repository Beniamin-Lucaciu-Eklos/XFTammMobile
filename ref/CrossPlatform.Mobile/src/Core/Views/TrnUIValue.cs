namespace Terranova.CrossPlatform.Mobile.Core.Views
{
    public class TrnUIValue<T>
    {
        public TrnUIValue()
        {
        }

        public TrnUIValue(T value, string description)
        {
            Value = value;
            Description = description;
        }

        public T Value { get; protected set; }

        public string Description { get; protected set; }

        public override string ToString()
        {
            return Description;
        }
    }
}