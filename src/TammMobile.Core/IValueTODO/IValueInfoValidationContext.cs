namespace TammMobile.Core
{
    public interface IValueInfoValidationContext : IObservable
    {
        void Validate(string propertyName, IValueInfoValidationStatus status);
        IValueInfoValidationStatus Validate();
    }
}
