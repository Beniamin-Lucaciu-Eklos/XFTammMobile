namespace Terranova.CrossPlatform.Core.Abstractions.Data
{
    public interface ITrnDto
    {
    }

    public interface ITrnInternalDto : ITrnDto
    {
        string CleanId { get; set; }
    }
}