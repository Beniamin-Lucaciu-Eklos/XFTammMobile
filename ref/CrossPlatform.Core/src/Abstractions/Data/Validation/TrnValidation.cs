namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public interface ITrnValidation
    {
    }

    public class TrnValidation : ITrnValidation
    {
        protected TrnValidation()
        {
        }

        public static ITrnValidation Against { get; } = new TrnValidation();
    }
}